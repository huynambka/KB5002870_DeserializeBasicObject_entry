using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Discovery.Internal;

[ClientCallableObjectFactory(ServerTypeId = "BDE83C9F-191E-4991-83F6-449DDC8D6F73")]
internal sealed class DiscoveryObjectFactory : ClientCallableObjectFactory
{
	private const string Case = "Case";

	private const string Source = "Source";

	private const string SourceGroup = "SourceGroup";

	private const string Custodian = "Custodian";

	private const string SavedSearch = "SavedSearch";

	private const string Export = "Export";

	private const string ObjectIdSeperator = ":";

	private static readonly char[] ObjectIdSeperators = new char[1] { ":"[0] };

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override object GetObjectById(string objectId)
	{
		SPWeb val = null;
		bool flag = false;
		string empty = string.Empty;
		int result = 0;
		try
		{
			if (string.IsNullOrEmpty(objectId))
			{
				throw new ArgumentNullException("objectId");
			}
			string[] array = objectId.Split(ObjectIdSeperators, 4, StringSplitOptions.None);
			if (array.Length != 2 && array.Length != 4)
			{
				throw new ArgumentException("objectId is of Invalid format");
			}
			if (array[0] != "Case")
			{
				throw new ArgumentException("objectId does not start with Case");
			}
			empty = "Case";
			if (!Guid.TryParse(array[1], out var result2))
			{
				throw new DiscoveryException("Error reading CaseId from objectId");
			}
			if (array.Length == 4)
			{
				empty = array[2];
				if (!int.TryParse(array[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out result))
				{
					ULS.SendTraceTag(1914627u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "VRS after parse");
					throw new DiscoveryException("Error reading ItemId from objectId");
				}
			}
			if (SPContext.Current.Web.ID == result2)
			{
				val = SPContext.Current.Web;
			}
			else
			{
				val = SPContext.Current.Site.OpenWeb(result2);
				flag = true;
			}
			if (val == null)
			{
				throw new DiscoveryException("Error loading the Case");
			}
			Case obj = new Case(val);
			object obj2 = null;
			switch (empty)
			{
			case "Case":
				obj2 = obj;
				break;
			case "Source":
			{
				if (!obj.TryGetSourceById(result, out var source))
				{
					return null;
				}
				obj2 = source;
				break;
			}
			case "SourceGroup":
			{
				if (!obj.TryGetSourceGroupById(result, out var sourceGroup))
				{
					return null;
				}
				obj2 = sourceGroup;
				break;
			}
			case "Custodian":
			{
				if (!obj.TryGetCustodianById(result, out var custodian))
				{
					return null;
				}
				obj2 = custodian;
				break;
			}
			case "SavedSearch":
			{
				if (!obj.TryGetSavedSearchById(result, out var savedSearch))
				{
					return null;
				}
				obj2 = savedSearch;
				break;
			}
			case "Export":
			{
				List<Export> exports = obj.Exports;
				foreach (Export item in exports)
				{
					if (item.ItemId == result)
					{
						obj2 = item;
					}
				}
				break;
			}
			}
			if (obj2 == null)
			{
				throw new DiscoveryException("Error creating the object from objectId");
			}
			return obj2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1914628u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.High, "DiscoveryObjectFactory: Error creating object from objectId " + ex.ToString());
			throw;
		}
		finally
		{
			if (flag)
			{
				val.Dispose();
			}
		}
	}

	internal static string CreateObjectId(Case parentCase)
	{
		return CombineObjectId("Case", parentCase.Id.ToString());
	}

	internal static string CreateObjectId(Source source)
	{
		return CombineObjectId(CreateObjectId(source.ParentCase), CombineObjectId("Source", source.ItemId.ToString(CultureInfo.InvariantCulture)));
	}

	internal static string CreateObjectId(SourceGroup sourceGroup)
	{
		return CombineObjectId(CreateObjectId(sourceGroup.ParentCase), CombineObjectId("SourceGroup", sourceGroup.ItemId.ToString(CultureInfo.InvariantCulture)));
	}

	internal static string CreateObjectId(Custodian custodian)
	{
		return CombineObjectId(CreateObjectId(custodian.ParentCase), CombineObjectId("Custodian", custodian.ItemId.ToString(CultureInfo.InvariantCulture)));
	}

	internal static string CreateObjectId(SavedSearch savedSearch)
	{
		return CombineObjectId(CreateObjectId(savedSearch.ParentCase), CombineObjectId("SavedSearch", savedSearch.ItemId.ToString(CultureInfo.InvariantCulture)));
	}

	internal static string CreateObjectId(Export export)
	{
		return CombineObjectId(CreateObjectId(export.ParentCase), CombineObjectId("Export", export.ItemId.ToString(CultureInfo.InvariantCulture)));
	}

	private static string CombineObjectId(string item1, string item2)
	{
		return string.Join(":", item1, item2);
	}
}
