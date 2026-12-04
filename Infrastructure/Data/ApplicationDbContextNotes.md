    the reason why we have ICurrentUser and ICurrentTenant here is
    because we want to use them in our SaveChanges method to automatically set the CreatedBy, UpdatedBy, DeletedBy
    fields in our entities that implement IAuditable interface.
    The actual value the current user and tenant is coming from the cookie of the request.
    the userId is already set in the Claims and tenantId is what we set in the applicationClaimsFactory
    when we create the ClaimsPrincipal for the user. So we can get the current user and tenant from the ClaimsPrincipal.
    this gets passed to the ApplicationDbContext via DI in the Program.cs.

        
    Read the below stuffs carefully:
        
    The values of ICurrentUser and ICurrentTenant come from the logged-in user’s cookie. 
    The chain has five links, and two of them are code you haven’t written yet.
    The flow

    1. At login, Identity builds the user’s claims. When someone signs in, SignInManager creates a ClaimsPrincipal: a list of facts about the user. It includes their user id (as the NameIdentifier claim) and their roles automatically. The institute_id claim isn’t automatic. It comes from the custom claims factory in the zip (AppUserClaimsPrincipalFactory), which reads ApplicationUser.InstituteId and adds it. That’s where the tenant value is first created.

    2. Those claims are saved in the auth cookie. ASP.NET encrypts and signs the claims into a cookie and sends it to the browser. Nothing about the current user or tenant is stored in memory on the server between requests.

    3. On every request, the cookie becomes HttpContext.User. The browser sends the cookie back, app.UseAuthentication() decrypts it, and the claims are available again as HttpContext.User. That’s why UseAuthentication() has to run before UseAuthorization() in Program.cs.

    4. CurrentUserService reads the claims. This is the Web-layer class that implements both interfaces:

        public Guid? UserId       => ReadGuidClaim(ClaimTypes.NameIdentifier);
        public Guid? InstituteId  => ReadGuidClaim(AppClaimTypes.InstituteId);

    It gets HttpContext through IHttpContextAccessor, finds the claim, and parses it into a Guid. If there’s no claim (not logged in, or a developer), it returns null.

    5. Dependency injection plugs it in. In Program.cs you register it:

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<CurrentUserService>();
        builder.Services.AddScoped<ICurrentUser>(sp => sp.GetRequiredService<CurrentUserService>());
        builder.Services.AddScoped<ICurrentTenant>(sp => sp.GetRequiredService<CurrentUserService>());

        When a request needs an ApplicationDbContext, DI sees that its constructor wants an ICurrentUser and an ICurrentTenant, creates a CurrentUserService, and passes it in. Those two lines that forward to the same class make both interfaces resolve to one object.

        The picture
        Login  → claims (user id, roles, institute_id) → cookie
        Request → cookie → HttpContext.User → CurrentUserService → ApplicationDbContext
        Details worth knowing
        Scoped means one per request. Each request gets its own CurrentUserService and its own ApplicationDbContext, so two users at the same moment can never see each other’s tenant. This is also why the filter reads the tenant from the context instead of a captured value.
        No database call is needed. The values come straight from the cookie, so reading them is free.
        A claim is only as fresh as the cookie. If you change a user’s InstituteId or roles in the database, their existing cookie still carries the old values until they log in again, or until you refresh it (Identity’s security stamp validation does that periodically).
        The value can be null in three cases: the person isn’t logged in (including during the login request itself), they’re a developer with no institute, or it’s code that runs outside a web request, like a background job or a seeder. The context treats null as “no tenant”, so for those cases you set InstituteId explicitly.
        The cookie is the source of truth, never the request body. Don’t read an institute id from a form field or a URL parameter, because a user could change it. The claim is signed, so the user can’t alter it.

        Since you’re staying manual with your queries, you’ll use the same ICurrentTenant in your handlers and services: you inject it and pass _currentTenant.InstituteId into the Where conditions we wrote. It’s the same value, just used directly instead of through filters.
         
        Now if we hadn't added this in the dbContext, then we have to add a claims or cookie decoder in every single query we write, 
        which is a lot of work and also error-prone. So this is the best way to do it.
     