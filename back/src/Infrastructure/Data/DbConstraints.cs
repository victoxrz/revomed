namespace Infrastructure.Data;

public static class DbConstraints
{
    public static class Patients
    {
        public const string IdnpUniqueIndex = "IX_Patients_Idnp";
    }

    public static class PatientLinks
    {
        public const string ActivePairUniqueIndex = "IX_PatientLinks_PatientId_AccountId_Active";
        public const string AccountIndex = "IX_PatientLinks_AccountId";
        public const string PatientForeignKey = "FK_PatientLinks_Patients_PatientId";
        public const string AccountForeignKey = "FK_PatientLinks_Accounts_AccountId";
    }

    public static class Triages
    {
        public const string PatientForeignKey = "FK_Triages_Patients_PatientId";
    }

    public static class Visits
    {
        public const string PatientForeignKey = "FK_Visits_Patients_PatientId";
        public const string TemplateForeignKey = "FK_Visits_Templates_TemplateId";
        public const string TriageForeignKey = "FK_Visits_Triages_TriageId";
    }
}
