using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class NamedActionParameterDictionary : Dictionary<string, ActionParameter>
{
	public new ActionParameter this[string actionParameterName]
	{
		get
		{
			if (actionParameterName == null)
			{
				throw new ArgumentNullException("actionParameterName");
			}
			if (actionParameterName.Length == 0 || actionParameterName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("actionParameterName", actionParameterName);
			}
			if (ContainsKey(actionParameterName))
			{
				return base[actionParameterName];
			}
			throw new MetadataObjectNotFoundException(typeof(ActionParameter), "Name=" + actionParameterName);
		}
		set
		{
			if (actionParameterName == null)
			{
				throw new ArgumentNullException("actionParameterName");
			}
			if (actionParameterName.Length == 0 || actionParameterName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("actionParameterName", actionParameterName);
			}
			if (value == null)
			{
				throw new ArgumentNullException("actionParameterName");
			}
			base[actionParameterName] = value;
		}
	}

	public NamedActionParameterDictionary()
	{
	}

	public NamedActionParameterDictionary(int size)
		: base(size)
	{
	}

	protected NamedActionParameterDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
