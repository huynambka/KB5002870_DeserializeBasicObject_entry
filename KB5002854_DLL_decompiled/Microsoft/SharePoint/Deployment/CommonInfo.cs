using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CommonInfo
{
	private const string PreSubElement = "_presubelement_";

	private const string PostSubElement = "_postsubelement_";

	private const string ObjectType = "_objecttype_";

	private CommonInfo()
	{
	}

	public static void GetFlags(SerializationInfo info, ref bool isPreSubElement, ref bool isPostSubElement)
	{
		SerializationInfoEnumerator enumerator = info.GetEnumerator();
		while (enumerator.MoveNext())
		{
			SerializationEntry current = enumerator.Current;
			if (current.Name == "_presubelement_")
			{
				isPreSubElement = true;
			}
			else if (current.Name == "_postsubelement_")
			{
				isPostSubElement = true;
			}
		}
		if (isPostSubElement)
		{
			isPreSubElement = false;
		}
	}

	public static void SetPreSubElement(SerializationInfo info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("_presubelement_", value: true);
	}

	public static void SetPostSubElement(SerializationInfo info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("_postsubelement_", value: true);
	}
}
