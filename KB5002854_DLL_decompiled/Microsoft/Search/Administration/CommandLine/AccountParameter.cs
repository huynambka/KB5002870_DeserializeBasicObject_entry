using System.Security.Principal;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Search.Administration.CommandLine;

internal class AccountParameter : Parameter
{
	private ActionParameter dependentParameter;

	internal override bool IsMissing
	{
		get
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Invalid comparison between Unknown and I4
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Invalid comparison between Unknown and I4
			SearchServiceInstance value = ((SPPersistedObjectCollection<SPServiceInstance>)(object)SPServer.Local.ServiceInstances).GetValue<SearchServiceInstance>();
			if (((SPPersistedObject)(object)value != (SPPersistedObject)null && (SPPersistedObject)(object)((SPServiceInstance)value).Service != (SPPersistedObject)null && (SPPersistedObject)(object)((SPWindowsService)/*isinst with value type is only supported in some contexts*/).ProcessIdentity != (SPPersistedObject)null && ((int)SPServer.LocalServerRole == 3 || (int)((SPWindowsService)/*isinst with value type is only supported in some contexts*/).ProcessIdentity.CurrentIdentityType == 3)) || (dependentParameter != null && (dependentParameter.Action != Action.Start || !dependentParameter.IsSpecified)))
			{
				m_Fields[0].Required = false;
			}
			return base.IsMissing;
		}
	}

	internal IdentityType IdentityType
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			string value = m_Fields[0].Value;
			return SearchAdminUtils.GetIdentityType(value);
		}
	}

	internal bool NeedPassword
	{
		get
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Invalid comparison between Unknown and I4
			try
			{
				return base.IsSpecified && !string.IsNullOrEmpty(GetValue()) && (int)IdentityType == 3;
			}
			catch (IdentityNotMappedException)
			{
				return false;
			}
		}
	}

	internal AccountParameter(ActionParameter dependentParameter, string name, bool requiredByDefault)
		: base(name, new Field(null, requiredByDefault), new AccountValidator())
	{
		this.dependentParameter = dependentParameter;
	}
}
