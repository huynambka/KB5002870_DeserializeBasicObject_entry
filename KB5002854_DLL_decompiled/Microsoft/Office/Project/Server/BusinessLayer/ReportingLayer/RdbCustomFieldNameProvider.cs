using System;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal abstract class RdbCustomFieldNameProvider
{
	private class AssignmentCustomFieldNameProvider : RdbCustomFieldNameProvider
	{
		private string taskSuffixStr;

		private string resourceSuffixStr;

		protected override void ReadNamingMetadata(IPlatformContext context)
		{
			context.Dal.Reporting.ReportingMetadata.GetAssignmentCustomFieldSuffix(out taskSuffixStr, out resourceSuffixStr);
		}

		public override string GetAdjustedCustomFieldName(string originalCustomFieldName, Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin origin)
		{
			return origin switch
			{
				Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin.AssignmentTask => string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { originalCustomFieldName, taskSuffixStr }), 
				Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin.AssignmentResource => string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { originalCustomFieldName, resourceSuffixStr }), 
				_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unexpected TimesheetCustomField origin encountered: {0}. Only Task and Resource are valid in this context", new object[1] { origin })), 
			};
		}
	}

	private class TimesheetCustomFieldNameProvider : RdbCustomFieldNameProvider
	{
		private string taskSuffixStr;

		private string resourceSuffixStr;

		private string assignmentTaskSuffixStr;

		private string assignmentResourceSuffixStr;

		protected override void ReadNamingMetadata(IPlatformContext context)
		{
			context.Dal.Reporting.ReportingMetadata.GetTimesheetCustomFieldSuffix(out taskSuffixStr, out resourceSuffixStr, out assignmentTaskSuffixStr, out assignmentResourceSuffixStr);
		}

		public override string GetAdjustedCustomFieldName(string originalCustomFieldName, Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin origin)
		{
			return origin switch
			{
				Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin.Task => string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { originalCustomFieldName, taskSuffixStr }), 
				Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin.AssignmentTask => string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { originalCustomFieldName, taskSuffixStr, assignmentTaskSuffixStr }), 
				Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin.Resource => string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { originalCustomFieldName, resourceSuffixStr }), 
				Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin.AssignmentResource => string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3] { originalCustomFieldName, resourceSuffixStr, assignmentResourceSuffixStr }), 
				_ => throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Unexpected TimesheetCustomField origin encountered: {0}.", new object[1] { origin })), 
			};
		}
	}

	protected abstract void ReadNamingMetadata(IPlatformContext context);

	public abstract string GetAdjustedCustomFieldName(string originalCustomFieldName, Microsoft.Office.Project.Server.Library.Reporting.TimesheetCustomFieldOrigin origin);

	public static RdbCustomFieldNameProvider GetInstanceForAssignmentCustomFields(IPlatformContext context)
	{
		RdbCustomFieldNameProvider rdbCustomFieldNameProvider = new AssignmentCustomFieldNameProvider();
		rdbCustomFieldNameProvider.ReadNamingMetadata(context);
		return rdbCustomFieldNameProvider;
	}

	public static RdbCustomFieldNameProvider GetInstanceForTimesheetCustomFields(IPlatformContext context)
	{
		RdbCustomFieldNameProvider rdbCustomFieldNameProvider = new TimesheetCustomFieldNameProvider();
		rdbCustomFieldNameProvider.ReadNamingMetadata(context);
		return rdbCustomFieldNameProvider;
	}
}
