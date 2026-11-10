namespace Domain.Common
{
    public abstract class LedgerBaseEntity
    {
        public Guid Id { get; protected set; }
        public Guid InstituteId { get; protected set; }
        public DateTime CreatedAt { get; protected set; }
        public Guid? CreatedBy { get; protected set; }
        public LedgerBaseEntity(Guid instituteId, Guid? createdBy)
        {
            if (instituteId == Guid.Empty)
            {
                throw new ArgumentException("InstituteId is required.", nameof(instituteId));
            }

            Id = Guid.NewGuid();
            InstituteId = instituteId;
            CreatedAt = DateTime.UtcNow;
            CreatedBy = createdBy;
        }

        // this is called constructor overloading, and we are using it to have a constructor
        // that takes parameters for our domain logic,
        // and a parameterless constructor for EF Core to use when it creates instances of our entities from the database.
        protected LedgerBaseEntity() { }
    }

    /*
        Q: why do we even need to set constructors here, in my other entities i did not set these and it works perfectly line
        Ans: 
        Because your other entities and the ledger have different needs, and “it works” means different things for each.

        Why your other entities work fine without constructors

        An entity like Employee or Section is mostly a record of facts. If a field is wrong, 
        say a blank name, the damage is local and easy to fix: someone edits the row. 
        The rules that exist (required, max length) are simple enough for Configure to enforce, 
        and anything else can be checked in a form or a service before saving. 
        Nothing else depends on a single row being perfect.

        Why the ledger is different

        In the ledger, the rules are the whole point, and they’re not simple field checks:

        An entry must balance, and that depends on all its lines together.
        A line must have exactly one of debit and credit.
        Posted entries can never change.

        If these are broken, nothing crashes. The books are just quietly wrong, and every trial balance, 
        invoice report and payslip built on top is wrong with them. That kind of bug is expensive to find later, 
        so we make an invalid ledger impossible to create instead of hoping every caller remembers to check.

        Constructors (and private setters) are how you do that. With public setters and no constructor, 
        new JournalLine { Debit = -50, Credit = 20 } compiles and saves without complaint. With a validating constructor, that line can’t exist.

        What you get beyond safety

        Testing. Your milestone includes unit tests for the ledger rules. 
        A test like “unbalanced entry is rejected” only works if the Domain class itself rejects it. 
        If the rule lives only in a service or a database constraint, you need a database to test it.
        One place for each rule. The rule lives in the entity, 
        not copied into every use case that creates a journal entry (expense vouchers, fees, payroll all will).

        It’s a trade-off, not a law

        Constructors and private setters add code and ceremony. 
        For simple entities, skipping them is a reasonable choice, 
        and you don’t need to go back and change your existing ones. 
        I’d use this approach only where a wrong state is costly, which for your project means the ledger now, 
        and probably payroll and fee allocation later.

        If you’d rather keep the ledger simple for now and move the rules into a service, 
        that can work too, but you’d lose the guarantee that a bad entry can’t exist, 
        and your unit tests would have to go through the service. The ledger is where the approach pays off most.
     */
}
