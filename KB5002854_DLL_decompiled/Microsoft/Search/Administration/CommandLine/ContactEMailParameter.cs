using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Search.Administration.CommandLine;

internal class ContactEMailParameter : Parameter
{
	private ActionParameter dependentParameter;

	internal override bool IsMissing
	{
		get
		{
			SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SearchServiceInstance>();
			if (((SPPersistedObject)(object)value != (SPPersistedObject)null && (SPPersistedObject)(object)((SPServiceInstance)value).Service != (SPPersistedObject)null && !string.IsNullOrEmpty((((SPPersistedObject)((SPServiceInstance)value).Service).Clone() as SearchService).ContactEmail)) || (dependentParameter != null && (dependentParameter.Action != Action.Start || !dependentParameter.IsSpecified)))
			{
				m_Fields[0].Required = false;
			}
			return base.IsMissing;
		}
	}

	internal ContactEMailParameter(ActionParameter dependentParameter)
		: base("farmcontactemail", new Field(null, required: true), new RegexValidator("^[^ \\r\\t\\n\\f@]+@[^ \\r\\t\\n\\f@]+$"))
	{
		this.dependentParameter = dependentParameter;
	}
}
