namespace VanguardATS.Domain.Enums;

public enum UserRole
{
    Applicant = 1,
    Employer = 2,
    Admin = 3
}

public enum JobType
{
    FullTime = 1,
    PartTime = 2,
    Contract = 3,
    Internship = 4
}

public enum WorkMode
{
    Onsite = 1,
    Remote = 2,
    Hybrid = 3
}

public enum ApplicationStage
{
    Applied = 1,
    Screening = 2,
    TechnicalRound = 3,
    Interview = 4,
    Offer = 5,
    Rejected = 6
}