using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

internal class CamlQueryBuilder
{
	private class PropertyInternalDetails
	{
		internal readonly string FieldInternalName;

		internal readonly string FieldValueType;

		private readonly Func<ItemEntitySet, string, string> m_getConvertedValue;

		internal PropertyInternalDetails(string fieldInternalName, string fieldValueType = null, Func<ItemEntitySet, string, string> getConvertedValue = null)
		{
			if (fieldInternalName == null)
			{
				throw SPUtility.GetStandardArgumentNullException("fieldInternalName");
			}
			FieldInternalName = fieldInternalName;
			FieldValueType = fieldValueType ?? ((object)(SPFieldType)2).ToString();
			m_getConvertedValue = getConvertedValue ?? ((Func<ItemEntitySet, string, string>)((ItemEntitySet self, string value) => value));
		}

		internal string GetConvertedValue(ItemEntitySet self, EdmParserNode parseNode)
		{
			if (self == null)
			{
				throw SPUtility.GetStandardArgumentNullException("self");
			}
			if (parseNode == null)
			{
				throw SPUtility.GetStandardArgumentNullException("parseNode");
			}
			return m_getConvertedValue(self, parseNode.Value);
		}
	}

	private const string OrderByQuery = "<OrderBy Override=\"TRUE\"><FieldRef Name=\"FileDirRef\" /><FieldRef Name=\"FileLeafRef\" /></OrderBy>";

	private const string FieldQueryTemplate = "<{0}><FieldRef Name=\"{1}\" /><Value Type=\"Text\">{2}</Value></{0}>";

	private static readonly string[] s_viewFields = new string[23]
	{
		"ID", "ItemChildCount", "Last_x0020_Modified", "Created_x0020_Date", "Created", "Modified", "FileRef", "File_x0020_Size", "FSObjType", "DocConcurrencyNumber",
		"ParentUniqueId", "ContentVersion", "StreamHash", "MetaInfo", "SMTotalFileStreamSize", "SharedWithDetails", "PrincipalCount", "PermMask", "_UIVersion", "MediaServiceFastMetadata",
		"OriginatorId", "_ip_UnifiedCompliancePolicyUIAction", "_VirusStatus"
	};

	private static readonly string[] s_additionalViewFieldsForActivities = new string[3] { "UniqueId", "FileLeafRef", "ProgId" };

	private static readonly Dictionary<string, PropertyInternalDetails> s_propertyNameToInternalDetailsMap = new Dictionary<string, PropertyInternalDetails>(StringComparer.CurrentCultureIgnoreCase)
	{
		{
			"Name",
			new PropertyInternalDetails("FileRef", ((object)(SPFieldType)2).ToString(), (ItemEntitySet self, string value) => SPUtility.ConcatUrls(self.FolderUrl, value).Substring(1))
		},
		{
			"webUrl",
			new PropertyInternalDetails("FileRef", ((object)(SPFieldType)2).ToString(), (ItemEntitySet self, string value) => value.StartsWith("/", StringComparison.Ordinal) ? value.Substring(1) : value)
		},
		{
			"size",
			new PropertyInternalDetails("SMTotalFileStreamSize", ((object)(SPFieldType)2).ToString())
		},
		{
			"lastModifiedDateTime",
			new PropertyInternalDetails("Modified", ((object)(SPFieldType)4).ToString())
		},
		{
			"folder",
			new PropertyInternalDetails("FSObjType", ((object)(SPFieldType)1).ToString())
		}
	};

	private static readonly Dictionary<FieldRefUsage, HashSet<string>> s_usageToFieldNamesMapIncludingNonIndexedColumns = new Dictionary<FieldRefUsage, HashSet<string>>
	{
		{
			(FieldRefUsage)1,
			new HashSet<string>(StringComparer.CurrentCultureIgnoreCase) { "FileRef", "SMTotalFileStreamSize", "Modified", "FSObjType" }
		},
		{
			(FieldRefUsage)0,
			new HashSet<string>(StringComparer.CurrentCultureIgnoreCase) { "FileRef", "FSObjType" }
		}
	};

	private static readonly Dictionary<FieldRefUsage, HashSet<string>> s_usageToFieldNamesMap = new Dictionary<FieldRefUsage, HashSet<string>>
	{
		{
			(FieldRefUsage)1,
			new HashSet<string>(StringComparer.CurrentCultureIgnoreCase) { "FileRef" }
		},
		{
			(FieldRefUsage)0,
			new HashSet<string>(StringComparer.CurrentCultureIgnoreCase) { "FileRef" }
		}
	};

	private ItemEntitySet m_parent;

	private static string UniqueIdQueryTemplate = "<Where><Eq><FieldRef Name=\"UniqueId\" /><Value Type=\"Text\">{0}</Value></Eq></Where>";

	private static readonly Guid ApplyViewRestrictionsKillSwitch = Guid.Parse("d63f83af-3971-46ac-aec4-2fbb5a939ff9");

	private static readonly Guid AssumeTokenBase64KillSwitch = Guid.Parse("3605e842-ea99-40d6-9692-b216547259be");

	private static readonly Guid AllowListItemExpandKillSwitch = Guid.Parse("1c7a883d-09b4-444c-9926-f3580e94927e");

	private static readonly Guid AllowOrderByFolderKillSwitch = Guid.Parse("EF528B8E-0ED5-4A0D-8047-B2360C1AE314");

	private CamlQueryBuilder(ItemEntitySet parent)
	{
		m_parent = parent;
	}

	internal static SPQuery BuildCamlQuery(RESTfulQuery restQuery, ItemEntitySet parent)
	{
		CamlQueryBuilder camlQueryBuilder = new CamlQueryBuilder(parent);
		return camlQueryBuilder.BuildCamlQuery(restQuery);
	}

	private SPQuery BuildCamlQuery(RESTfulQuery restQuery)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.DatesInUtc = true;
		SetProjectedFields(val);
		SetViewFields(val, restQuery);
		SetRowLimit(val, restQuery);
		SetPagingPosition(val, restQuery);
		SetViewQuery(val, restQuery);
		val.Folder = m_parent.List.ParentWeb.GetFolder(FileServiceHelper.ConvertPathToResourcePath(m_parent.FolderUrl));
		return val;
	}

	internal static SPQuery BuildCamlQueryForListItem(int id)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.DatesInUtc = true;
		val.Query = "<Where><Eq><FieldRef Name=\"ID\"></FieldRef><Value Type=\"Integer\">" + id + "</Value></Eq></Where>";
		val.QueryOpt = (SPQueryOpt)2;
		val.RowLimit = 1u;
		val.SingleItemId = id;
		val.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		SPQuery val2 = val;
		SetProjectedFields(val2);
		return val2;
	}

	internal static SPQuery BuildCamlQueryForListItem(Guid uniqueId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.DatesInUtc = true;
		val.Query = "<Where><Eq><FieldRef Name=\"UniqueId\"></FieldRef><Value Type=\"Guid\">" + uniqueId.ToString("B") + "</Value></Eq></Where>";
		val.QueryOpt = (SPQueryOpt)1;
		val.RowLimit = 1u;
		val.ViewAttributes = "Scope=\"RecursiveAll\" ModerationType=\"Moderator\"";
		SPQuery val2 = val;
		SetProjectedFields(val2);
		return val2;
	}

	internal static SPQuery BuildCamlQuery(SPList list, string queryRootFolderServerRelativeUrl, string id, FileSystemItemIdType idType, FileServiceConstants.FieldQueryType queryType, uint rowLimit = 0u)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.ViewAttributes = "Scope=\"RecursiveAll\"";
		if (idType == FileSystemItemIdType.Path)
		{
			val.Query = GetPathBasedQuery(queryRootFolderServerRelativeUrl, id, queryType);
		}
		else
		{
			val.Query = GetUniqueIdBasedQuery(id);
		}
		val.DatesInUtc = true;
		SetProjectedFields(val);
		RESTfulOperationContext current = RESTfulOperationContext.Current;
		RESTfulQuery currentQuery = SPObjectFactory.Instance.CurrentQuery;
		if ((current == null || current.WildcardPath == null || !current.WildcardPath.StartsWith("listItem")) && (currentQuery == null || !currentQuery.ShouldExpandProperty("listItem")))
		{
			SetViewFields(val, null);
		}
		if (rowLimit != 0)
		{
			val.RowLimit = rowLimit;
		}
		val.Folder = list.RootFolder;
		return val;
	}

	internal static string EncodePagingToken(SPListItemCollectionPosition position)
	{
		string pagingInfo = position.PagingInfo;
		ListDictionary pagingDict = position.PagingDict;
		if (pagingDict.Contains("p_FileDirRef"))
		{
			pagingDict.Remove("p_FileDirRef");
		}
		if (pagingDict.Contains("RootFolder"))
		{
			pagingDict.Remove("RootFolder");
		}
		return SPHttpUtility.Base64UrlEncode(position.SerializePagingInfo());
	}

	private static string GetUniqueIdBasedQuery(string uniqueId)
	{
		return string.Format(CultureInfo.InvariantCulture, UniqueIdQueryTemplate, new object[1] { uniqueId });
	}

	private static string GetPathBasedQuery(string folderServerRelativeUrl, string id, FileServiceConstants.FieldQueryType queryType)
	{
		int num = id.LastIndexOf('/');
		string fieldValue = id.Substring(num + 1);
		string text = folderServerRelativeUrl;
		if (num > 0)
		{
			text = SPUrlUtility.CombineUrl(text, id.Substring(0, num));
		}
		return "<OrderBy Override=\"TRUE\"><FieldRef Name=\"FileDirRef\" /><FieldRef Name=\"FileLeafRef\" /></OrderBy>" + GetWhereQuery(GetAndQuery(GetFieldQuery("FileDirRef", text, FileServiceConstants.FieldQueryType.Eq), GetFieldQuery("FileLeafRef", fieldValue, queryType)));
	}

	internal static void SetProjectedFields(SPQuery camlQuery)
	{
		camlQuery.ProjectedFields = "<Field Name=\"Author_x005f_Name\" Type=\"Lookup\" FieldRef=\"Author\" ShowField=\"Name\" /><Field Name=\"Author_x005f_Title\" Type=\"Lookup\" FieldRef=\"Author\" ShowField=\"Title\" /><Field Name=\"Editor_x005f_Name\" Type=\"Lookup\" FieldRef=\"Editor\" ShowField=\"Name\" /><Field Name=\"Editor_x005f_Title\" Type=\"Lookup\" FieldRef=\"Editor\" ShowField=\"Title\" />";
	}

	private static void SetViewFields(SPQuery camlQuery, RESTfulQuery restQuery)
	{
		bool flag = true;
		if (!FeatureHelper.Instance.IsKilled(ApplyViewRestrictionsKillSwitch, "20171201", "ApplyViewRestrictionsKillSwitch"))
		{
			RESTfulOperationContext current = RESTfulOperationContext.Current;
			RESTfulQuery currentQuery = SPObjectFactory.Instance.CurrentQuery;
			flag = (current == null || current.WildcardPath == null || !current.WildcardPath.StartsWith("listItem")) && (currentQuery == null || !currentQuery.ShouldExpandProperty("listItem"));
		}
		if (!flag)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment
		}))
		{
			string[] array = s_viewFields;
			foreach (string attribute in array)
			{
				WriteAttributeString(xmlWriter, attribute);
			}
			if (restQuery != null)
			{
				RestSelectExpandQuery restSelectExpandQuery = restQuery.Select;
				if (restSelectExpandQuery != null && (restSelectExpandQuery.Properties.ContainsKey("image") || restSelectExpandQuery.Properties.ContainsKey("photo")))
				{
					WriteAttributeString(xmlWriter, "MetaInfo");
				}
			}
			xmlWriter.Flush();
		}
		stringBuilder.Append("<FieldRef Name=\"Author\"/>");
		stringBuilder.Append("<FieldRef Name=\"Author_x005f_Name\" />");
		stringBuilder.Append("<FieldRef Name=\"Author_x005f_Title\" />");
		stringBuilder.Append("<FieldRef Name=\"Editor\"/>");
		stringBuilder.Append("<FieldRef Name=\"Editor_x005f_Name\" />");
		stringBuilder.Append("<FieldRef Name=\"Editor_x005f_Title\" />");
		stringBuilder.Append("<FieldRef Name=\"AppAuthor\"/>");
		stringBuilder.Append("<FieldRef Name=\"AppEditor\"/>");
		stringBuilder.Append("<FieldRef Name=\"FolderChildCount\"/>");
		camlQuery.ViewFields = stringBuilder.ToString();
	}

	internal static string GetQueryViewFieldsForActivities()
	{
		HttpContext.Current.Request.ServerVariables["HydrateFileHash"] = "false";
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment
		}))
		{
			string[] array = s_viewFields;
			foreach (string attribute in array)
			{
				WriteAttributeString(xmlWriter, attribute);
			}
			string[] array2 = s_additionalViewFieldsForActivities;
			foreach (string attribute2 in array2)
			{
				WriteAttributeString(xmlWriter, attribute2);
			}
			xmlWriter.Flush();
		}
		stringBuilder.Append("<FieldRef Name=\"Author\"/>");
		stringBuilder.Append("<FieldRef Name=\"Author_x005f_Name\" />");
		stringBuilder.Append("<FieldRef Name=\"Author_x005f_Title\" />");
		stringBuilder.Append("<FieldRef Name=\"Editor\"/>");
		stringBuilder.Append("<FieldRef Name=\"Editor_x005f_Name\" />");
		stringBuilder.Append("<FieldRef Name=\"Editor_x005f_Title\" />");
		stringBuilder.Append("<FieldRef Name=\"AppAuthor\"/>");
		stringBuilder.Append("<FieldRef Name=\"AppEditor\"/>");
		stringBuilder.Append("<FieldRef Name=\"FolderChildCount\"/>");
		return stringBuilder.ToString();
	}

	internal static void SetRowLimit(SPQuery camlQuery, RESTfulQuery restQuery)
	{
		if (!FeatureHelper.Instance.IsKilled(FileServiceConstants.CapTopInsteadOfFailingKillSwitch, "20180129", "CapTopInsteadOfFailingKillSwitch"))
		{
			camlQuery.RowLimit = (uint)restQuery.GetRowLimit();
		}
		else if (restQuery.QueryableExpression != null && restQuery.QueryableExpression.Take.HasValue && restQuery.QueryableExpression.Take.Value > 0)
		{
			uint value = (uint)restQuery.QueryableExpression.Take.Value;
			if (value > 5000)
			{
				ULS.SendTraceTag(19171479u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Maximum number of rows that can be requested is 5000. Number of rows requested : {0}", new object[1] { value });
				throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Maximum number of rows that can be requested is 5000");
			}
			camlQuery.RowLimit = value;
		}
		else
		{
			camlQuery.RowLimit = 200u;
		}
	}

	internal static void SetPagingPosition(SPQuery camlQuery, RESTfulQuery restQuery)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		if (restQuery.QueryableExpression != null && !string.IsNullOrEmpty(restQuery.QueryableExpression.SkipToken))
		{
			string text = restQuery.QueryableExpression.SkipToken;
			if (!FeatureHelper.Instance.IsKilled(AssumeTokenBase64KillSwitch, "20180208", "Base64DecodeSkipTokensKillSwitch"))
			{
				text = SPHttpUtility.Base64UrlDecode(text);
			}
			else if (!text.Contains("="))
			{
				text = SPHttpUtility.Base64UrlDecode(text);
			}
			camlQuery.ListItemCollectionPosition = new SPListItemCollectionPosition(text);
		}
	}

	private void SetViewQuery(SPQuery camlQuery, RESTfulQuery restQuery)
	{
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected O, but got Unknown
		HttpContext.Current.Request.ServerVariables["HydrateFileHash"] = "false";
		if (restQuery.Expand != null && !restQuery.Expand.IsEmpty)
		{
			if (!FeatureHelper.Instance.IsKilled(AllowListItemExpandKillSwitch, "20171201", "AllowListItemExpandKillSwitch"))
			{
				int num = restQuery.Expand.Properties.Count;
				if (restQuery.Expand.Properties.ContainsKey("listItem"))
				{
					num--;
				}
				if (restQuery.Expand.Properties.ContainsKey("thumbnails"))
				{
					num--;
					HttpContext.Current.Request.ServerVariables["BlockThumbnailDimensionResolution"] = "true";
				}
				if (num > 0)
				{
					throw new NotSupportedException();
				}
			}
			else
			{
				RestSelectExpandQuery value = null;
				if (restQuery.Expand.Properties.Count != 1 || !restQuery.Expand.Properties.TryGetValue("thumbnails", out value))
				{
					throw new NotSupportedException();
				}
				HttpContext.Current.Request.ServerVariables["BlockThumbnailDimensionResolution"] = "true";
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
		{
			ConformanceLevel = ConformanceLevel.Fragment
		}))
		{
			if (restQuery.QueryableExpression != null && restQuery.QueryableExpression.Filter != null)
			{
				EdmParserNode filter = restQuery.QueryableExpression.Filter;
				if (filter.Exp1 != null && filter.Exp1.TokenValue != null && filter.Exp1.TokenValue.Equals("folder", StringComparison.OrdinalIgnoreCase))
				{
					if (filter.TokenType != Tokens.Ne || (filter.Exp2 != null && filter.Exp2.Value != null && !filter.Exp2.Value.Equals("null", StringComparison.OrdinalIgnoreCase)))
					{
						throw new NotSupportedFileServiceException(null, exposeMessageToClient: true);
					}
					HttpContext.Current.Request.ServerVariables["Filter"] = "folder ne null";
				}
				else
				{
					SPListItemEntityCollectionCamlQueryBuilderUtilities.SetWhere<PropertyInternalDetails>(xmlWriter, restQuery.QueryableExpression.Filter, (SetFieldRefDelegate<PropertyInternalDetails>)SetFieldRef, (SetValueDelegate<PropertyInternalDetails>)SetValue, new GetConvertedValueDelegate(ConvertValue));
				}
			}
			if (restQuery.QueryableExpression != null && restQuery.QueryableExpression.OrderBys != null)
			{
				if (!FeatureHelper.Instance.IsKilled(AllowOrderByFolderKillSwitch, "02/07/2018", "AllowOrderByFolderKillSwitch") && FileServiceHelper.IsNonIndexedColumnQueryAllowed())
				{
					string text = HttpContext.Current.Request.QueryString["orderby"] ?? HttpContext.Current.Request.QueryString["$orderby"];
					if (!string.IsNullOrEmpty(text) && text.IndexOf("folder asc", StringComparison.OrdinalIgnoreCase) < 0)
					{
						foreach (EdmParserNode orderBy in restQuery.QueryableExpression.OrderBys)
						{
							if (orderBy.Exp1.Value != null && orderBy.Exp1.Value.Equals("folder", StringComparison.OrdinalIgnoreCase))
							{
								orderBy.TokenType = Tokens.Desc;
								orderBy.TokenValue = "desc";
								break;
							}
						}
					}
				}
				SPListItemEntityCollectionCamlQueryBuilderUtilities.SetOrderBy<PropertyInternalDetails>(xmlWriter, restQuery.QueryableExpression.OrderBys, (SetFieldRefDelegate<PropertyInternalDetails>)SetFieldRef);
			}
			else
			{
				xmlWriter.WriteStartElement("OrderBy");
				SetFieldRef(xmlWriter, "webUrl", (FieldRefUsage)1, delegate(XmlWriter w)
				{
					w.WriteAttributeString("Ascending", "TRUE");
				});
				xmlWriter.WriteEndElement();
			}
			xmlWriter.Flush();
		}
		camlQuery.Query = stringBuilder.ToString();
	}

	private void SetValue(XmlWriter writer, EdmParserNode parseNode, PropertyInternalDetails propertyDetails)
	{
		if (parseNode.NodeType != EdmParserNodeType.Literal)
		{
			throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString(CultureInfo.CurrentUICulture, "REST_GenericInvalidQuery", new object[0]));
		}
		string fieldValueType = propertyDetails.FieldValueType;
		writer.WriteStartElement("Value");
		writer.WriteAttributeString("Type", fieldValueType);
		writer.WriteValue(propertyDetails.GetConvertedValue(m_parent, parseNode));
		writer.WriteEndElement();
	}

	private static void WriteAttributeString(XmlWriter xmlWriter, string attribute)
	{
		xmlWriter.WriteStartElement("FieldRef");
		xmlWriter.WriteAttributeString("Name", attribute);
		xmlWriter.WriteEndElement();
	}

	private static string GetWhereQuery(string innerQuery)
	{
		return "<Where>" + innerQuery + "</Where>";
	}

	private static string GetAndQuery(string str1, string str2)
	{
		return "<And>" + str1 + str2 + "</And>";
	}

	private static string GetFieldQuery(string fieldName, string fieldValue, FileServiceConstants.FieldQueryType queryType)
	{
		return string.Format(CultureInfo.InvariantCulture, "<{0}><FieldRef Name=\"{1}\" /><Value Type=\"Text\">{2}</Value></{0}>", new object[3]
		{
			queryType.ToString(),
			fieldName,
			SPHttpUtility.XmlValueEncode(fieldValue)
		});
	}

	private string ConvertValue(string propertyName, EdmParserNode parseNode)
	{
		PropertyInternalDetails propertyInternalDetails = GetPropertyInternalDetails(propertyName);
		return propertyInternalDetails.GetConvertedValue(m_parent, parseNode);
	}

	private static PropertyInternalDetails GetPropertyInternalDetails(string propertyName)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw SPUtility.GetStandardArgumentNullException("propertyName");
		}
		if (!s_propertyNameToInternalDetailsMap.TryGetValue(propertyName, out var value))
		{
			throw new NotSupportedException();
		}
		return value;
	}

	private static PropertyInternalDetails SetFieldRef(XmlWriter writer, string propertyName, FieldRefUsage fieldRefUsage, Action<XmlWriter> attributeAction = null)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		PropertyInternalDetails propertyInternalDetails = GetPropertyInternalDetails(propertyName);
		string fieldInternalName = propertyInternalDetails.FieldInternalName;
		CheckFieldRefUsage(propertyInternalDetails, fieldRefUsage);
		writer.WriteStartElement("FieldRef");
		writer.WriteAttributeString("Name", fieldInternalName);
		attributeAction?.Invoke(writer);
		writer.WriteEndElement();
		return propertyInternalDetails;
	}

	private static void CheckFieldRefUsage(PropertyInternalDetails propertyDetails, FieldRefUsage fieldRefUsage)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> value = null;
		if (FileServiceHelper.IsNonIndexedColumnQueryAllowed())
		{
			if (!s_usageToFieldNamesMapIncludingNonIndexedColumns.TryGetValue(fieldRefUsage, out value))
			{
				throw new NotSupportedException();
			}
		}
		else if (!s_usageToFieldNamesMap.TryGetValue(fieldRefUsage, out value))
		{
			throw new NotSupportedException();
		}
		if (!value.Contains(propertyDetails.FieldInternalName))
		{
			ULS.SendTraceTag(19171480u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "The field {0} either does not exist or cannot be used in a {1} query.", new object[2] { propertyDetails.FieldInternalName, fieldRefUsage });
			throw new NotSupportedFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, $"The property {propertyDetails.FieldInternalName} is not supported for {((object)fieldRefUsage).ToString()}.");
		}
	}
}
