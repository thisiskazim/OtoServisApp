namespace OtoServis.Application.Customers.Liste;

public sealed record CustomerSummary(int Total, int Individual, int Corporate, int WithoutEmail);

public enum CustomerSegment { All, Individual, Corporate, WithoutEmail }

public enum CustomerListOrder { NameAscending, NewestFirst }
