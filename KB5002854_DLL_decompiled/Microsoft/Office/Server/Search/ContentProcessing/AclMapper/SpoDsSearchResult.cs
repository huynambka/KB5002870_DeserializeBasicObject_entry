using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Security.Principal;
using System.Text;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

public class SpoDsSearchResult : IDirectorySearchResult
{
	public enum PropertyType
	{
		StringProperty,
		SidProperty,
		GuidProperty
	}

	private readonly ResultPropertyCollection properties;

	private readonly IDictionary<string, PropertyType> propertyNames;

	internal SpoDsSearchResult(ResultPropertyCollection props, IDictionary<string, PropertyType> propertyNames)
	{
		this.propertyNames = propertyNames;
		properties = props;
	}

	public string GetProperty(string propertyName)
	{
		if (!propertyNames.ContainsKey(propertyName))
		{
			return null;
		}
		propertyNames.TryGetValue(propertyName, out var value);
		return value switch
		{
			PropertyType.SidProperty => GetSidProperty(propertyName), 
			PropertyType.GuidProperty => GetGuidProperty(propertyName), 
			_ => GetStringProperty(propertyName), 
		};
	}

	private string GetGuidProperty(string propertyName)
	{
		if (!properties.Contains(propertyName))
		{
			return null;
		}
		try
		{
			if (properties[propertyName][0] is string g)
			{
				return new Guid(g).ToString();
			}
			if (properties[propertyName][0] is byte[] b)
			{
				return new Guid(b).ToString();
			}
			return null;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6853393u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Exception while getting property '{0}' from SpoDs result: {1}", new object[2] { propertyName, ex });
			return null;
		}
	}

	private string GetStringProperty(string propertyName)
	{
		if (!properties.Contains(propertyName))
		{
			return null;
		}
		if (properties[propertyName][0] is string result)
		{
			return result;
		}
		if (properties[propertyName][0] is byte[] bytes)
		{
			return Encoding.ASCII.GetString(bytes);
		}
		return null;
	}

	private string GetSidProperty(string propertyName)
	{
		if (!properties.Contains(propertyName))
		{
			return null;
		}
		try
		{
			byte[] binaryForm = (byte[])properties[propertyName][0];
			SecurityIdentifier securityIdentifier = new SecurityIdentifier(binaryForm, 0);
			return securityIdentifier.Value;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17040920u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Exception while getting property '{0}' from SpoDs result: {1}", new object[2] { propertyName, ex });
			return null;
		}
	}
}
