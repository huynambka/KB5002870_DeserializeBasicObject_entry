using System;
using System.Collections;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

internal class RoutableField
{
	internal const char TokenSeparator = '|';

	private string guidToken;

	private string internalNameToken;

	private string localizedNameToken;

	internal string Guid => guidToken;

	internal string InternalName => internalNameToken;

	internal string Title => localizedNameToken;

	private RoutableField()
	{
	}

	private RoutableField(string guidString, string internalNameString, string localNameString)
	{
		guidToken = guidString;
		internalNameToken = internalNameString;
		localizedNameToken = localNameString;
	}

	internal RoutableField(SPField field)
	{
		guidToken = field.Id.ToString();
		internalNameToken = field.InternalName;
		localizedNameToken = field.Title;
	}

	public override string ToString()
	{
		return guidToken + '|' + internalNameToken + '|' + localizedNameToken;
	}

	internal object GetMatchingPropertyIfAny(Hashtable properties)
	{
		if (properties[guidToken] != null)
		{
			return properties[guidToken];
		}
		if (properties[internalNameToken] != null)
		{
			return properties[internalNameToken];
		}
		if (properties[localizedNameToken] != null)
		{
			return properties[localizedNameToken];
		}
		return null;
	}

	internal object GetMatchingTaxonomyPropertyIfAny(Hashtable properties, SPContentType ct, out Guid sspId)
	{
		//IL_010a: Expected O, but got Unknown
		TaxonomyField taxonomyField = null;
		sspId = System.Guid.Empty;
		object obj = null;
		try
		{
			taxonomyField = (TaxonomyField)(object)ct.Fields[new Guid(guidToken)];
			sspId = taxonomyField.SspId;
			obj = GetMatchingPropertyIfAny(properties);
			if (string.IsNullOrEmpty((string)obj) && taxonomyField != null)
			{
				SPField field = ct.Fields[taxonomyField.TextField];
				RoutableField routableField = new RoutableField(field);
				obj = routableField.GetMatchingPropertyIfAny(properties);
			}
		}
		catch (ArgumentException ex)
		{
			ULS.SendTraceTag(1664510067u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "ArgumentException in GetMatchingTaxonomyPropertyIfAny: Content Type {0} did not have a taxonomy field {1}. {2}", ct.Name, InternalName, ex.Message);
		}
		catch (FormatException ex2)
		{
			ULS.SendTraceTag(1664510068u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "FormatException in GetMatchingTaxonomyPropertyIfAny: Content Type {0} did not have a taxonomy field {1} or {2} was not a valid field ID. {3}", ct.Name, InternalName, guidToken, ex2.Message);
		}
		catch (SPException ex3)
		{
			SPException ex4 = ex3;
			ULS.SendTraceTag(1664510069u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "SPException in GetMatchingTaxonomyPropertyIfAny: Content Type {0} did not have a taxonomy field {1}. {2}", ct.Name, InternalName, ((Exception)(object)ex4).Message);
		}
		return obj;
	}

	internal static RoutableField GetFromString(string s)
	{
		string[] array = s.Split('|');
		return new RoutableField(array[0], array[1], array[2]);
	}
}
