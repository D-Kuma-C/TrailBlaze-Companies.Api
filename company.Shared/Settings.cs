namespace company.Shared;

public class Settings
{
    public static string studentApiName = "student-api";
    public static string companyApiName = "company-api";
    public static string employeeApiName = "employee-api";

    public static string cvparserSubscriberName = "cvparser-subscriber";
    public static string companySubscriberName = "company-subscriber";
    public static string employeeSubscriberName = "employee-subscriber";
    public static string studentSubscriberName = "student-subscriber";
    public static string studentEventDispatcherName = "student-eventdispatcher";
    public static string companyEventDispatcherName = "company-eventdispatcher";


    public static string[] additionalSources = [studentApiName, "dafda", "dafda-extentions", companyApiName, employeeApiName, "outbox", studentEventDispatcherName, studentSubscriberName, companyEventDispatcherName, companySubscriberName, cvparserSubscriberName, employeeSubscriberName];
}
