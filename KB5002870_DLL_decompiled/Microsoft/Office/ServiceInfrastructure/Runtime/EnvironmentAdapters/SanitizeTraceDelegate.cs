namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public delegate bool SanitizeTraceDelegate(uint tagId, string category, ref string message);
