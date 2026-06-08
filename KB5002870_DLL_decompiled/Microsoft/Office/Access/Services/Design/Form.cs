using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Access.SharedClient;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Infrastructure;

namespace Microsoft.Office.Access.Services.Design;

public class Form : AccessStorageObject
{
	private const string recordSourceAttribute = "data-moa-recordsource";

	private const string rowSourceQueryAttribute = "data-moa-rowsourcefortablequery";

	private const string relatedItemsDataSourceAttribute = "data-moa-relateditemsdatasource";

	private const string launchFormAttribute = "data-moa-launchform";

	private const string relatedItemsDisplayFormAttribute = "data-moa-relateditemsdisplayform";

	private const string relatedItemsSortFieldAttribute = "data-moa-relateditemssortfield";

	private const string tileSourceAttribute = "data-moa-tilesource";

	private const string pivotElementNounAttribute = "data-moa-sourcenoun";

	private const string pivotElementTargetFormAttribute = "data-moa-targetform";

	private const string sourceObjectFormAttribute = "data-moa-sourceobject";

	private const string parentFormAttribute = "data-moa-parent";

	private const string primaryDisplayFieldAttribute = "data-moa-rowsourceprimarydisplayfield";

	private const string secondaryDisplayFieldAttribute = "data-moa-rowsourcesecondarydisplayfield";

	private const string sortFieldAttribute = "data-moa-sortfield";

	private const string controlSourceAttribute = "data-moa-controlsource";

	private const string relatedItemsRelatedFieldAttribute = "data-moa-relateditemsrelatedfield";

	private const string boundFieldAttribute = "data-moa-rowsourceboundfield";

	private const string groupbyFieldAttribute = "data-moa-groupby";

	private const string linkMasterFieldsAttribute = "data-moa-linkmasterfields";

	private const string linkChildFieldsAttribute = "data-moa-linkchildfields";

	private const string primaryAttribute = "data-moa-primary";

	private const string secondaryAttribute = "data-moa-secondary";

	private const string captionAttribute = "data-moa-caption";

	private const string thumbAttribute = "data-moa-thumb";

	private const string datasheetCaptionAttribute = "data-moa-datasheetcaption";

	private const string labelforAttribute = "data-moa-labelfor";

	private const string idAttribute = "id";

	private const string relatedItemsFieldAttribute = "data-moa-relateditemsfield";

	private const string typeAttribute = "data-moa-type";

	private const string calcFieldAttribute = "data-moa-calcfield";

	private const string relatedItemsCalcFieldAttribute = "data-moa-relateditemscalculationfield";

	private const string ScriptType = "text/javascript";

	private const string ExpressionName = "script";

	private const string ExpressionTypeName = "type";

	private const string ExpressionIDName = "id";

	private const string appsForOfficeIdAttribute = "data-moa-agaveid";

	private const string AgaveControlInfo = "<div id='{0}' data-moa-type='Access.AppForOffice' data-moa-agaveid='{1}' data-moa-agavesiteurl='{2}' data-moa-agavetargettype='{3}' data-moa-agaveappversion='{4}' data-moa-agavestoretype='{5}' data-moa-agaveassetid='{6}' data-moa-agaveassetstoreid='{7}' style='POSITION: absolute; WIDTH: {8}px; HEIGHT: {9}px; LEFT: 0px; TOP: {10}px;' xmlns='{11}'></div>";

	private const string formatAttribute = "data-moa-format";

	private const int AppsForOfficeDefaultWidth = 402;

	private const int AppsForOfficeDefaultHeight = 402;

	private const int GridAdjustment = 2;

	private static readonly string[] ControlFormatsToSanitize = new string[1] { "Rich Text" };

	private static readonly Dictionary<InternalType, int> s_childObjectOrder = new Dictionary<InternalType, int>
	{
		{
			InternalType.UIMacro,
			0
		},
		{
			InternalType.EmbeddedExpression,
			1
		},
		{
			InternalType.SqlObject,
			2
		}
	};

	private List<ObjectSourceInfo> m_supportingObjects = new List<ObjectSourceInfo>();

	internal override string ContentType => "text/html";

	protected override string Folder => "Forms";

	protected override string FileExtension => ".html";

	internal override string Definition
	{
		get
		{
			if (base.ProcessedDefinition == null && base.ProcessedContents != null && base.Definition != null)
			{
				string formRecordSource = GetFormRecordSource(base.ProcessedDefinition);
				XNamespace axlNamespace = Axl.AxlNamespace;
				XElement xElement = new XElement(axlNamespace + "FormDef", new XElement(axlNamespace + "RecordSource", formRecordSource), new XElement(axlNamespace + "Html", new XCData(base.Definition)));
				foreach (AccessObject item in base.ChildObjects.OrderBy((AccessObject child) => s_childObjectOrder[child.ObjectTypeNumber]))
				{
					xElement.Add(Axl.Parse(item.Definition));
				}
				base.ProcessedDefinition = xElement.ToString();
			}
			return base.ProcessedDefinition;
		}
	}

	protected override IEnumerable<ObjectSourceInfo> SupportingObjects => m_supportingObjects;

	internal override byte[] Contents
	{
		get
		{
			if (base.ProcessedContents == null && base.ProcessedDefinition != null)
			{
				string text = string.Empty;
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				XElement xElement = Axl.Parse(base.ProcessedDefinition);
				XName name = xElement.Name.Namespace + "Html";
				XElement xElement2 = xElement.Element(name);
				ProcessEmbeddedObject<UIMacro>(xElement, "UserInterfaceMacros");
				ProcessEmbeddedObject<Query>(xElement, "Query");
				EmbeddedExpression embeddedExpression = ProcessEmbeddedObject<EmbeddedExpression>(xElement, "Expressions");
				if (embeddedExpression != null && embeddedExpression.Contents != null)
				{
					XElement xElement3 = XElement.Parse(xElement2.Value);
					if (xElement3 == null)
					{
						ULS.SendTraceTag(1077729u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Medium, "Unable to find a valid form definition in the new form while embedding the expression script: {0}", Definition);
						throw new ApplicationDesignException(AccessServerMessageId.FormException_GenericAXLValidation, base.Name);
					}
					XNamespace xNamespace = xElement3.Name.Namespace;
					XElement xElement4 = xElement3.Element(xNamespace + "head");
					if (xElement4 == null)
					{
						ULS.SendTraceTag(1077730u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Medium, "Unable to find a the <head> element in the new form while embedding the expression script: {0}", Definition);
						throw new ApplicationDesignException(AccessServerMessageId.FormException_GenericAXLValidation, base.Name);
					}
					RemoveEmbeddedExpressionNodes(xElement3);
					XElement content = CreateXhtmlScriptBlock(xNamespace, "expressionscripts", new string(uTF8Encoding.GetChars(embeddedExpression.Contents)));
					xElement4.Add(content);
					xElement2.Value = xElement3.ToString();
				}
				if (xElement2 != null)
				{
					text = xElement2.Value;
					base.ProcessedContents = uTF8Encoding.GetBytes(text);
				}
				if (base.ProcessedContents == null)
				{
					ULS.SendTraceTag(266820u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Medium, "Unable to find a valid form definition in the new form: {0}", Definition);
					throw new ApplicationDesignException(AccessServerMessageId.FormException_GenericAXLValidation, base.Name);
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Medium))
				{
					try
					{
						XElement.Parse(text);
						ULS.SendTraceTag(897684u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Verbose, "Form definition is very well formed XML: {0}", xElement2.Value);
					}
					catch (XmlException ex)
					{
						ULS.SendTraceTag(897685u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Medium, "Form definition is not well formed XML: {0} {1}", ex.Message, xElement2.Value);
						throw;
					}
				}
				ExtractSourceInfo();
			}
			return base.ProcessedContents;
		}
	}

	internal bool IsUserModified
	{
		get
		{
			bool result = true;
			XElement formHtml = GetFormHtml();
			XName elementName = XName.Get("div", formHtml.Name.NamespaceName);
			XElement firstElementWithAttribute = XmlUtilities.GetFirstElementWithAttribute(formHtml, elementName, "data-quickcreated");
			if (firstElementWithAttribute != null)
			{
				string value = firstElementWithAttribute.Attribute("data-quickcreated").Value;
				if (!string.IsNullOrEmpty(value) && Convert.ToBoolean(value, CultureInfo.InvariantCulture))
				{
					result = false;
				}
			}
			return result;
		}
	}

	public Form()
		: base(InternalType.Form)
	{
	}

	public static string SanitizeFormBody(string formBody)
	{
		try
		{
			XElement xElement = XElement.Parse(formBody);
			Func<XElement, bool> predicate = (XElement element) => element.Attribute("data-moa-format") != null && element.Attribute("data-moa-caption") != null && -1 != Array.IndexOf(ControlFormatsToSanitize, element.Attribute("data-moa-format").Value);
			foreach (XElement item in xElement.Descendants().Where(predicate))
			{
				XAttribute xAttribute = item.Attribute("data-moa-caption");
				xAttribute.Value = SafeHtmlWrapper.GetSafeHtml(xAttribute.Value, 1200, 1200, 64, null).TrimStart('\ufeff');
			}
			return xElement.ToString();
		}
		catch (XmlException ex)
		{
			ULS.SendExceptionTag(7120590u, ULSCat.msoulscat_ACCSRV_Data, ex, "Failed to sanitize the form body.");
			throw;
		}
	}

	public static string SanitizeFormBodyContents(string formBodyContents)
	{
		string formBody = "<body>" + formBodyContents + "</body>";
		int num = "<body>".Length + "</body>".Length;
		string text = SanitizeFormBody(formBody);
		string text2 = text.Substring("<body>".Length, text.Length - num);
		return text2.Trim();
	}

	private static string GetFormRecordSource(string formDefinition)
	{
		if (string.IsNullOrWhiteSpace(formDefinition))
		{
			return null;
		}
		try
		{
			int startIndex = formDefinition.IndexOf("data-moa-recordsource", StringComparison.OrdinalIgnoreCase);
			int num = formDefinition.IndexOf("\"", startIndex, StringComparison.OrdinalIgnoreCase) + 1;
			int num2 = formDefinition.IndexOf("\"", num, StringComparison.OrdinalIgnoreCase);
			return formDefinition.Substring(num, num2 - num);
		}
		catch (ArgumentException)
		{
		}
		return null;
	}

	internal static AccessObject GetFormObject(Application app, string formName)
	{
		ApplicationCommandScope commandScope = app.GetCommandScope(ContextScope.Current.User, UserPrivileges.ReadMetadata);
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetFormDefinition");
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "GetAccessObject");
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		secureSqlCommand.Parameters.Add("@objectName", SqlDbType.NVarChar).Value = formName;
		secureSqlCommand.Parameters.Add("@objectTypeNumber", SqlDbType.Int).Value = 102;
		using DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
		using (SqlDataReader reader = secureSqlCommand.ExecuteReaderLogged(commandScope))
		{
			dataTable.Load(reader);
		}
		if (dataTable.Rows.Count > 0)
		{
			return AccessObjectFactory.CreateAccessObjectFromDataRow(dataTable.Rows[0]);
		}
		return null;
	}

	internal static string GetFormDefinition(Application app, string formName)
	{
		return GetFormObject(app, formName)?.DefinitionNode["Html"].InnerText;
	}

	internal override void Update(string newDescription, XmlNode newDefinition)
	{
		string definition = Definition;
		base.Update(newDescription, newDefinition);
		UpdateAppsForOfficeInSQL(definition, Definition);
	}

	internal override void Rename(string newName)
	{
		ULS.SendTraceTag(2144415u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessStorageObject.Rename: ID: '{0}'. Name: '{1}'. New Name: '{2}'.", base.ID, base.Name, newName);
		if (string.Equals(base.Name, newName, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(2144416u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AccessStorageObject.Rename: No changes detected. Name: '{0}'.", base.Name);
			return;
		}
		string oldName = base.Name;
		Definition = FixFormDefinitionForRename(oldName, newName);
		ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			using SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction();
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				base.Name = newName;
				FixEmbeddedMacrosOnRename(commandScope, sqlTransaction, oldName, newName);
				secureSqlCommand.Parameters.Clear();
				FixEmbeddedExpressionsOnRename(commandScope, sqlTransaction, newName);
				secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectStorageUpdate");
				secureSqlCommand.CommandType = CommandType.StoredProcedure;
				base.NameFixupTransaction = sqlTransaction;
				InitializeStorageUpdateParameters(secureSqlCommand);
				try
				{
					try
					{
						secureSqlCommand.ExecuteNonQueryLogged(commandScope);
					}
					catch (SqlException ex)
					{
						if (ex.Number == 2627)
						{
							throw new ApplicationDesignException(AccessServerMessageId.ObjectAlreadyExists);
						}
						throw;
					}
					secureSqlCommand.Parameters.Clear();
					List<DependencyType> dependencyTypes = new List<DependencyType>
					{
						DependencyType.Subform,
						DependencyType.RelatedItemForm
					};
					AccessObject.InitializeUpdateObjectDependenciesSupportingObjectNameCommand(secureSqlCommand, oldName, newName, dependencyTypes);
					secureSqlCommand.ExecuteNonQueryLogged(commandScope);
					UpdateDependentObjects(commandScope, sqlTransaction, oldName, base.Name, base.ID);
					sqlTransaction.Commit();
				}
				catch (ConnectionRetryException)
				{
					throw;
				}
				catch (Exception ex3)
				{
					sqlTransaction.Rollback();
					ULS.SendExceptionTag(2144417u, ULSCat.msoulscat_ACCSRV_Design, ex3, "Failed to apply T-SQL command(s): '{0}'. Transaction rolled back.", secureSqlCommand.CommandText);
					throw;
				}
			}
			catch
			{
				base.Name = oldName;
				throw;
			}
			finally
			{
				base.NameFixupTransaction = null;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
	}

	internal static XElement GetFormHtmlFromDefinition(string formDefinition)
	{
		try
		{
			XElement xElement = XmlUtilities.ParseWithoutValidation(formDefinition);
			XName name = xElement.Name.Namespace + "Html";
			XElement xElement2 = xElement.Element(name);
			return XmlUtilities.ParseWithoutValidation(xElement2.Value);
		}
		catch (ArgumentNullException)
		{
			return null;
		}
	}

	internal static ArrayList GetAppsForOfficeIdsInFormHtml(XElement formHtml)
	{
		XName descendentName = XName.Get("div", formHtml.Name.NamespaceName);
		IEnumerable<XElement> elementsWithGivenAttribute = XmlUtilities.GetElementsWithGivenAttribute(formHtml, descendentName, "data-moa-agaveid");
		ArrayList arrayList = new ArrayList();
		foreach (XElement item in elementsWithGivenAttribute)
		{
			string value = item.Attribute("id").Value;
			if (!string.IsNullOrEmpty(value))
			{
				arrayList.Add(value);
			}
		}
		return arrayList;
	}

	internal static ArrayList GetAppsForOfficeSettingsThatNeedDeletion(string oldDefinition, string newDefinition)
	{
		ArrayList arrayList = new ArrayList();
		XElement formHtmlFromDefinition = GetFormHtmlFromDefinition(oldDefinition);
		ArrayList appsForOfficeIdsInFormHtml = GetAppsForOfficeIdsInFormHtml(formHtmlFromDefinition);
		if (appsForOfficeIdsInFormHtml.Count > 0)
		{
			XElement formHtmlFromDefinition2 = GetFormHtmlFromDefinition(newDefinition);
			ArrayList appsForOfficeIdsInFormHtml2 = GetAppsForOfficeIdsInFormHtml(formHtmlFromDefinition2);
			foreach (string item in appsForOfficeIdsInFormHtml)
			{
				if (!appsForOfficeIdsInFormHtml2.Contains(item))
				{
					arrayList.Add(item);
				}
			}
		}
		return arrayList;
	}

	private static void UpdateAppsForOfficeInSQL(string oldDefinition, string newDefinition)
	{
		ArrayList appsForOfficeSettingsThatNeedDeletion = GetAppsForOfficeSettingsThatNeedDeletion(oldDefinition, newDefinition);
		if (appsForOfficeSettingsThatNeedDeletion == null || appsForOfficeSettingsThatNeedDeletion.Count <= 0)
		{
			return;
		}
		ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		try
		{
			secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectsDeleteByObjectName");
			secureSqlCommand.CommandType = CommandType.StoredProcedure;
			foreach (string item in appsForOfficeSettingsThatNeedDeletion)
			{
				secureSqlCommand.Parameters.Clear();
				secureSqlCommand.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = item;
				secureSqlCommand.ExecuteNonQueryLogged();
			}
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(6325142u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.High, "Form.Update: Failed to remove the AppsForOffice Settings information from SQL. Exception thrown: {{{0}}}.", ex);
			throw;
		}
	}

	private static XElement CreateXhtmlScriptBlock(XNamespace xmlNamespace, string idAttributeValue, string script)
	{
		return new XElement(xmlNamespace + "script", new XAttribute("type", "text/javascript"), new XAttribute("id", idAttributeValue), "/*", new XCData("*/ " + script + " /*"), "*/");
	}

	private T ProcessEmbeddedObject<T>(XElement formDefinition, string embeddedObjectRootNode) where T : AccessObject, new()
	{
		XName name = formDefinition.Name.Namespace + embeddedObjectRootNode;
		XElement xElement = formDefinition.Element(name);
		T val = new T();
		if (xElement != null)
		{
			using (XmlReader xmlReader = xElement.CreateReader())
			{
				xmlReader.MoveToContent();
				bool flag = false;
				if (xmlReader.GetAttribute("Name") == null)
				{
					string name2 = base.Name;
					val.Name = name2;
				}
				else
				{
					string attribute = xmlReader.GetAttribute("Name");
					val.Name = attribute;
				}
				foreach (AccessObject childObject in base.ChildObjects)
				{
					if (childObject.ObjectTypeNumber != val.ObjectTypeNumber)
					{
						continue;
					}
					if (childObject.Name == val.Name || base.NameFixupTransaction != null)
					{
						flag = true;
						if (base.NameFixupTransaction == null)
						{
							XmlDocument xmlDocument = new XmlDocument();
							xmlDocument.Load(xmlReader);
							childObject.Update(base.Description, xmlDocument);
						}
						val = (T)childObject;
					}
					else
					{
						childObject.Delete();
					}
				}
				if (!flag)
				{
					string definition = xmlReader.ReadOuterXml();
					val.Definition = definition;
					if (base.ID > 0)
					{
						int? parentId = base.ID;
						val.ParentId = parentId;
						val.Create();
					}
					base.ChildObjects.Add(val);
				}
			}
			return val;
		}
		foreach (AccessObject childObject2 in base.ChildObjects)
		{
			if (childObject2.ObjectTypeNumber == val.ObjectTypeNumber)
			{
				childObject2.Delete();
			}
		}
		return null;
	}

	internal string InsertAppForOfficeInForm(ApplicationCommandScope scope, SqlTransaction transaction, InsertAppsForOfficeInfo insertAppsForOfficeInfo)
	{
		XElement formHtml = GetFormHtml();
		XElement rootNode = XmlUtilities.ParseWithoutValidation(Definition);
		XElement xElement = null;
		XName xName = XName.Get("div", formHtml.Name.NamespaceName);
		ULS.SendTraceTag(4327045u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Form.InsertAppsForOffice Begin");
		IEnumerable<XElement> elementsWithGivenAttribute = XmlUtilities.GetElementsWithGivenAttribute(formHtml, xName, "data-moa-type");
		foreach (XElement item in elementsWithGivenAttribute)
		{
			string value = item.Attribute("data-moa-type").Value;
			if (!string.IsNullOrEmpty(value) && (string.Equals(value, "Access.ListSection", StringComparison.Ordinal) || string.Equals(value, "Access.Section", StringComparison.Ordinal)))
			{
				xElement = item;
				break;
			}
		}
		if (xElement != null && insertAppsForOfficeInfo != null)
		{
			try
			{
				bool flag = false;
				XElement xElement2 = XmlUtilities.GetLastElementWithAttribute(xElement, xName, "data-moa-type");
				if (xElement2 == null)
				{
					xElement2 = xElement;
					flag = true;
				}
				Dictionary<string, string> dictionary = ParseStyles(xElement2.Attribute("style").Value);
				int num = PixelCountFromString(dictionary["top"]) + PixelCountFromString(dictionary["height"]) + 10;
				int num2 = ((!flag) ? (num - num % 10) : 0);
				string markup = string.Format(CultureInfo.InvariantCulture, "<div id='{0}' data-moa-type='Access.AppForOffice' data-moa-agaveid='{1}' data-moa-agavesiteurl='{2}' data-moa-agavetargettype='{3}' data-moa-agaveappversion='{4}' data-moa-agavestoretype='{5}' data-moa-agaveassetid='{6}' data-moa-agaveassetstoreid='{7}' style='POSITION: absolute; WIDTH: {8}px; HEIGHT: {9}px; LEFT: 0px; TOP: {10}px;' xmlns='{11}'></div>", Guid.NewGuid().ToString("N"), insertAppsForOfficeInfo.Id, insertAppsForOfficeInfo.StoreId, insertAppsForOfficeInfo.TargetType, insertAppsForOfficeInfo.AppVersion, insertAppsForOfficeInfo.CurrentStoreType, insertAppsForOfficeInfo.AssetId, insertAppsForOfficeInfo.AssetStoreId, (insertAppsForOfficeInfo.Width != 0) ? (insertAppsForOfficeInfo.Width + 2) : 402, (insertAppsForOfficeInfo.Height != 0) ? (insertAppsForOfficeInfo.Height + 2) : 402, num2.ToString(CultureInfo.InvariantCulture), formHtml.Name.NamespaceName);
				XElement content = XmlUtilities.ParseWithoutValidation(markup);
				if (flag)
				{
					xElement2.Add(content);
				}
				else
				{
					xElement2.AddAfterSelf(content);
				}
				foreach (XElement item2 in elementsWithGivenAttribute)
				{
					string value2 = item2.Attribute("data-moa-type").Value;
					if (!string.IsNullOrEmpty(value2) && string.Equals(value2, "Access.ListForm", StringComparison.Ordinal))
					{
						XAttribute xAttribute = item2.Attribute("data-moa-formunlock");
						if (xAttribute != null)
						{
							xAttribute.Value = "false";
							break;
						}
					}
				}
				UpdateObjectDefinition(scope, transaction, UpdateFormHtml(rootNode, formHtml.ToString()));
			}
			catch (Exception ex)
			{
				ULSEvent.eventAccSrvFailedToInsertAppForOffice.Send(insertAppsForOfficeInfo.Id, insertAppsForOfficeInfo.StoreId, ex.Message + " " + ex.StackTrace);
				throw;
			}
			ULS.SendTraceTag(4327046u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Form.InsertAppsForOffice End");
		}
		else
		{
			ULSEvent.eventAccSrvFailedToInsertAppForOffice.Send(insertAppsForOfficeInfo.Id, insertAppsForOfficeInfo.StoreId, "There is no container div");
		}
		return formHtml.ToString();
	}

	private static int GridFromPixels(int pixels, int blockWidth, int blockGutter, int padding)
	{
		return (int)Math.Round((double)(pixels - padding) / (double)(blockWidth + blockGutter));
	}

	private static int PixelFromGrid(int gridBlock, int blockWidth, int blockGutter, int padding)
	{
		return gridBlock * (blockWidth + blockGutter) + padding;
	}

	internal static Dictionary<string, string> ParseStyles(string stylesValue)
	{
		string[] source = SharedHelper.ToLower(stylesValue).Split(';');
		return (from style in source
			select style.Split(':') into parts
			where parts.Length == 2
			select parts).ToDictionary((string[] parts) => parts[0].Trim(), (string[] parts) => parts[1].Trim());
	}

	protected static int PixelCountFromString(string pixelValue)
	{
		if (pixelValue.EndsWith("px", StringComparison.Ordinal))
		{
			pixelValue = pixelValue.Substring(0, pixelValue.Length - "px".Length);
		}
		if (!int.TryParse(pixelValue, out var result))
		{
			ULS.SendTraceTag(4327048u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "PixelCountFromString: pixelString parameter has invalid value: '{0}'.", pixelValue);
		}
		return result;
	}

	internal override void NameFixup(ApplicationCommandScope scope, SqlTransaction transaction, NameFixupType type, string oldName, string newName)
	{
		XElement formHtml = GetFormHtml();
		XElement xElement = XmlUtilities.ParseWithoutValidation(Definition);
		XName descendentName = XName.Get("div", formHtml.Name.NamespaceName);
		ULS.SendTraceTag(2144418u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Form.NameFixup Begin");
		switch (type)
		{
		case NameFixupType.TableRecordSourceRename:
		case NameFixupType.QueryRecordSourceRename:
		{
			XName descendentName2 = XName.Get("RecordSource", xElement.Name.NamespaceName);
			XmlUtilities.UpdateValueofFirstDescendent(xElement, descendentName2, oldName, newName);
			XmlUtilities.UpdateAttributeValueofFirstDescendent(formHtml, descendentName, "data-moa-recordsource", oldName, newName);
			XmlUtilities.UpdateAttributeOfAllDescendents(formHtml, descendentName, "data-moa-rowsourcefortablequery", oldName, newName);
			XmlUtilities.UpdateAttributeOfAllDescendents(formHtml, descendentName, "data-moa-relateditemsdatasource", oldName, newName);
			XmlUtilities.UpdateAttributeOfAllDescendents(formHtml, descendentName, "data-moa-tilesource", oldName, newName);
			XmlUtilities.UpdateAttributeOfAllDescendents(formHtml, descendentName, "data-moa-sourcenoun", oldName, newName);
			UpdateObjectDefinition(scope, transaction, UpdateFormHtml(xElement, formHtml.ToString()));
			break;
		}
		case NameFixupType.FormRename:
			XmlUtilities.UpdateAttributeOfAllDescendents(formHtml, descendentName, "data-moa-launchform", oldName, newName);
			XmlUtilities.UpdateAttributeOfAllDescendents(formHtml, descendentName, "data-moa-relateditemsdisplayform", oldName, newName);
			XmlUtilities.UpdateAttributeOfAllDescendents(formHtml, descendentName, "data-moa-targetform", oldName, newName);
			XmlUtilities.UpdateAttributeOfAllDescendents(formHtml, descendentName, "data-moa-sourceobject", oldName, newName);
			UpdateObjectDefinition(scope, transaction, UpdateFormHtml(xElement, formHtml.ToString()));
			break;
		}
		ULS.SendTraceTag(2144419u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Form.NameFixup End");
	}

	internal override void NameFixup(ApplicationCommandScope scope, SqlTransaction transaction, NameFixupType type, string parentObjectName, IList<KeyValuePair<string, string>> renamedColumnSequence, Dictionary<int, string> dependentQueries)
	{
		XElement formHtml = GetFormHtml();
		XElement rootNode = XmlUtilities.ParseWithoutValidation(Definition);
		XName xName = XName.Get("div", formHtml.Name.NamespaceName);
		ULS.SendTraceTag(2365581u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Form.NameFixup Begin");
		if (type == NameFixupType.ParentTableColumnRename)
		{
			XElement firstElementWithAttribute = XmlUtilities.GetFirstElementWithAttribute(formHtml, xName, "data-moa-recordsource");
			if (firstElementWithAttribute != null)
			{
				foreach (KeyValuePair<string, string> item in renamedColumnSequence)
				{
					UpdateFormAttributesForColumnRenameInCurrentTable(formHtml, xName, item, dependentQueries, parentObjectName);
					UpdateRelatedTableAttributes(formHtml, xName, item, parentObjectName, dependentQueries);
				}
				UpdateObjectDefinition(scope, transaction, UpdateFormHtml(rootNode, formHtml.ToString()));
			}
		}
		ULS.SendTraceTag(2365582u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Form.NameFixup End");
	}

	internal override void UpdateDependentObjects(ApplicationCommandScope commandScope, SqlTransaction transaction, string oldName, string newName, int objectID)
	{
		ULS.SendTraceTag(2144448u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Form.UpdateDependentObjects: Source Name='{0}'.", newName);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		secureSqlCommand.Transaction = transaction;
		try
		{
			using DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			AccessObject.GetDependentObjects(secureSqlCommand, dataTable, objectID);
			foreach (DataRow row in dataTable.Rows)
			{
				int num = (int)row["DependentID"];
				IList<AccessObject> parentAndChildrenFromSql = AccessObjectCollection.GetParentAndChildrenFromSql(commandScope, secureSqlCommand, num);
				if (parentAndChildrenFromSql.Count == 0)
				{
					ULS.SendTraceTag(2144450u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Form.UpdateDependentObjects: Dependent query with ID '{0}' can't be found in the application and it is not refreshed.", num);
					continue;
				}
				foreach (AccessObject item in parentAndChildrenFromSql)
				{
					NameFixupType type = NameFixupType.FormRename;
					if (item.ObjectType == AccessObjectType.Form)
					{
						item.NameFixup(commandScope, transaction, type, oldName, newName);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2144451u, ULSCat.msoulscat_ACCSRV_Design, ex);
			throw;
		}
		ULS.SendTraceTag(2144452u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.UpdateDependentObjects: Finished. Source Name='{0}'.", newName);
	}

	internal void UpdateObjectDefinition(ApplicationCommandScope commandScope, SqlTransaction transaction, string newDefinition)
	{
		ULS.SendTraceTag(2144453u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Updating storage object {0} of type {1}.", base.Name, base.ObjectType);
		Definition = newDefinition;
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		try
		{
			secureSqlCommand.Transaction = transaction;
			secureSqlCommand.Parameters.Clear();
			secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ObjectStorageUpdate");
			secureSqlCommand.CommandType = CommandType.StoredProcedure;
			base.NameFixupTransaction = transaction;
			InitializeStorageUpdateParameters(secureSqlCommand);
			secureSqlCommand.ExecuteNonQueryLogged(commandScope);
			foreach (AccessObject childObject in base.ChildObjects)
			{
				if (childObject.ObjectType == AccessObjectType.Query)
				{
					AccessObject.UpdateSchemaCaches(commandScope, secureSqlCommand, childObject.Name);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(2144454u, ULSCat.msoulscat_ACCSRV_Design, ex);
			throw;
		}
		finally
		{
			base.NameFixupTransaction = null;
		}
	}

	private void ExtractSourceInfo()
	{
		XElement formHtml = GetFormHtml();
		if (IsAppHomeForm(formHtml))
		{
			ExtractAttributeValue(formHtml, "data-moa-tilesource", DependencyType.Form);
			ExtractAttributeValue(formHtml, "data-moa-sourcenoun", DependencyType.Form);
			ExtractAttributeValue(formHtml, "data-moa-targetform", DependencyType.Subform);
			return;
		}
		XName elementName = XName.Get("div", formHtml.Name.NamespaceName);
		XElement firstElementWithAttribute = XmlUtilities.GetFirstElementWithAttribute(formHtml, elementName, "data-moa-recordsource");
		if (firstElementWithAttribute != null && !string.IsNullOrEmpty(firstElementWithAttribute.Attribute("data-moa-recordsource").Value))
		{
			AddToSupportingObjects(firstElementWithAttribute.Attribute("data-moa-recordsource").Value, DependencyType.Form);
		}
		ExtractAttributeValue(formHtml, "data-moa-relateditemsdatasource", DependencyType.Form);
		ExtractAttributeValue(formHtml, "data-moa-rowsourcefortablequery", DependencyType.Form);
		ExtractAttributeValue(formHtml, "data-moa-launchform", DependencyType.RelatedItemForm);
		ExtractAttributeValue(formHtml, "data-moa-relateditemsdisplayform", DependencyType.RelatedItemForm);
		ExtractAttributeValue(formHtml, "data-moa-sourceobject", DependencyType.Subform);
	}

	private static bool IsAppHomeForm(XElement root)
	{
		XElement xElement = root.Descendants("div").FirstOrDefault((XElement node) => node.Attribute("data-moa-type") != null && "access.form".Equals(node.Attribute("data-moa-type").Value, StringComparison.OrdinalIgnoreCase) && "_AppHomeForm".Equals(node.Attribute("id").Value, StringComparison.OrdinalIgnoreCase));
		return xElement != null;
	}

	private void ExtractAttributeValue(XElement formHtml, string attributeName, DependencyType valueType)
	{
		XName descendentName = XName.Get("div", formHtml.Name.NamespaceName);
		IEnumerable<XElement> elementsWithGivenAttribute = XmlUtilities.GetElementsWithGivenAttribute(formHtml, descendentName, attributeName);
		foreach (XElement item in elementsWithGivenAttribute)
		{
			string value = item.Attribute(attributeName).Value;
			if (!string.IsNullOrEmpty(value))
			{
				AddToSupportingObjects(value, valueType);
			}
		}
	}

	private void AddToSupportingObjects(string name, DependencyType type)
	{
		if (!string.Equals(name, base.Name, StringComparison.Ordinal) || (type != DependencyType.Subform && type != DependencyType.RelatedItemForm))
		{
			ObjectSourceInfo objectSourceInfo = new ObjectSourceInfo(name, type);
			if (!m_supportingObjects.Contains(objectSourceInfo, new ObjectSourceInfoComparer()))
			{
				m_supportingObjects.Add(objectSourceInfo);
			}
		}
	}

	private XElement GetFormHtml()
	{
		XElement xElement = XmlUtilities.ParseWithoutValidation(Definition);
		XName name = xElement.Name.Namespace + "Html";
		XElement xElement2 = xElement.Element(name);
		return XmlUtilities.ParseWithoutValidation(xElement2.Value);
	}

	private string FixFormDefinitionForRename(string oldName, string newName)
	{
		XElement rootNode = XmlUtilities.ParseWithoutValidation(Definition);
		XElement formHtml = GetFormHtml();
		string text = NormalizeNameString(oldName);
		string text2 = NormalizeNameString(newName);
		XName xName = XName.Get("div", formHtml.Name.NamespaceName);
		XmlUtilities.UpdateAttributeOfAllDescendents(formHtml, xName, "data-moa-parent", text, text2);
		XElement firstElementWithAttribute = XmlUtilities.GetFirstElementWithAttribute(formHtml, xName, "data-moa-type");
		if (firstElementWithAttribute != null)
		{
			string value = firstElementWithAttribute.Attribute("data-moa-type").Value;
			if (IsFormType(value) && firstElementWithAttribute.Attribute("id") != null && string.Equals(firstElementWithAttribute.Attribute("id").Value, text, StringComparison.OrdinalIgnoreCase))
			{
				firstElementWithAttribute.Attribute("id").Value = text2;
			}
		}
		RemoveEmbeddedExpressionNodes(formHtml);
		return UpdateFormHtml(rootNode, formHtml.ToString());
	}

	private static void RemoveEmbeddedExpressionNodes(XElement formHtml)
	{
		XName name = XName.Get("script", formHtml.Name.NamespaceName);
		IEnumerable<XElement> source = from script in formHtml.Descendants(name)
			where "expressionscripts".Equals(script.Attribute("id").Value, StringComparison.OrdinalIgnoreCase) && "text/javascript".Equals(script.Attribute("type").Value, StringComparison.OrdinalIgnoreCase)
			select script;
		source.Remove();
	}

	private void FixEmbeddedExpressionsOnRename(ApplicationCommandScope commandScope, SqlTransaction transaction, string newName)
	{
		foreach (AccessObject childObject in base.ChildObjects)
		{
			if (childObject.ObjectType != AccessObjectType.EmbeddedExpression)
			{
				continue;
			}
			using (SecureSqlCommand secureSqlCommand = commandScope.CreateCommand())
			{
				try
				{
					secureSqlCommand.Transaction = transaction;
					secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "UpdateObjectName");
					secureSqlCommand.CommandType = CommandType.StoredProcedure;
					childObject.Name = newName;
					secureSqlCommand.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = childObject.Name;
					secureSqlCommand.Parameters.Add("@objectId", SqlDbType.Int).Value = childObject.ID;
					secureSqlCommand.ExecuteNonQueryLogged();
					secureSqlCommand.Parameters.Clear();
					secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "UpdateStorageObjectName");
					secureSqlCommand.Parameters.Add("@filePath", SqlDbType.NVarChar, 128).Value = ((EmbeddedExpression)childObject).FilePath;
					secureSqlCommand.Parameters.Add("@objectId", SqlDbType.Int).Value = childObject.ID;
					secureSqlCommand.ExecuteNonQueryLogged();
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(2487567u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.High, "Form Update: Embedded expression update failed. Exception thrown: {{{0}}}.", ex);
					throw;
				}
			}
			((EmbeddedExpression)childObject).UpdateObjectDefinition(commandScope, transaction, childObject.Definition);
		}
	}

	private void FixEmbeddedMacrosOnRename(ApplicationCommandScope commandScope, SqlTransaction transaction, string oldName, string newName)
	{
		string b = NormalizeNameString(oldName);
		string str = NormalizeNameString(newName);
		foreach (AccessObject childObject in base.ChildObjects)
		{
			if (childObject.ObjectType != AccessObjectType.UIMacro)
			{
				continue;
			}
			XElement xElement = XmlUtilities.ParseWithoutValidation(childObject.Definition);
			XName elementName = XName.Get("UserInterfaceMacro", xElement.Name.NamespaceName);
			IEnumerable<XElement> elementsWithName = XmlUtilities.GetElementsWithName(xElement, elementName);
			foreach (XElement item in elementsWithName)
			{
				if (item.Attribute("For") != null && string.Equals(item.Attribute("For").Value, b, StringComparison.OrdinalIgnoreCase))
				{
					item.Attribute("For").Value = SharedHelper.ToLower(str);
				}
			}
			UpdateEmbeddedMacrosOnRename(commandScope, transaction, newName, (UIMacro)childObject, xElement.ToString());
		}
	}

	private static void UpdateEmbeddedMacrosOnRename(ApplicationCommandScope commandScope, SqlTransaction transaction, string newName, UIMacro macroObject, string newMacroDefinition)
	{
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		try
		{
			secureSqlCommand.Transaction = transaction;
			secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "UpdateObjectName");
			secureSqlCommand.CommandType = CommandType.StoredProcedure;
			macroObject.Name = newName;
			secureSqlCommand.Parameters.Clear();
			secureSqlCommand.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = macroObject.Name;
			secureSqlCommand.Parameters.Add("@objectId", SqlDbType.Int).Value = macroObject.ID;
			secureSqlCommand.ExecuteNonQueryLogged();
			secureSqlCommand.Parameters.Clear();
			macroObject.UpdateObjectDefinition(commandScope, transaction, newMacroDefinition);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(2482380u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.High, "Form Update: Embedded macro update failed. Exception thrown: {{{0}}}.", ex);
			throw;
		}
	}

	private static string UpdateFormHtml(XElement rootNode, string formHtml)
	{
		XElement xElement = rootNode.Element(rootNode.Name.Namespace + "Html");
		xElement.Value = formHtml;
		XmlDocument xmlDocumentFromXElement = XmlUtilities.GetXmlDocumentFromXElement(rootNode);
		return xmlDocumentFromXElement.OuterXml;
	}

	private static void UpdateCaptionAttribute(XElement rootNode, XName descendentName, KeyValuePair<string, string> renamedColumn)
	{
		IEnumerable<XElement> enumerable = from node in rootNode.Descendants(descendentName)
			where node.Attribute("data-moa-caption") != null && string.Equals(node.Attribute("data-moa-caption").Value, renamedColumn.Key)
			select node;
		foreach (XElement item in enumerable)
		{
			if (item.Attribute("data-moa-labelfor") == null)
			{
				continue;
			}
			string boundField = item.Attribute("data-moa-labelfor").Value;
			if (!string.IsNullOrEmpty(boundField))
			{
				XElement xElement = rootNode.Descendants(descendentName).FirstOrDefault((XElement boundnode) => boundnode.Attribute("id") != null && string.Equals(boundnode.Attribute("id").Value, boundField));
				if (xElement != null && xElement.Attribute("data-moa-controlsource") != null && string.Equals(xElement.Attribute("data-moa-controlsource").Value, renamedColumn.Value))
				{
					item.SetAttributeValue("data-moa-caption", renamedColumn.Value);
				}
			}
		}
	}

	private static void UpdateRelatedTableAttributes(XElement rootNode, XName descendentName, KeyValuePair<string, string> renamedColumn, string parentObjectName, Dictionary<int, string> dependentQueries)
	{
		string key = renamedColumn.Key;
		string value = renamedColumn.Value;
		IEnumerable<XElement> enumerable = from node in rootNode.Descendants(descendentName)
			where node.Attribute("data-moa-rowsourcefortablequery") != null && (string.Equals(node.Attribute("data-moa-rowsourcefortablequery").Value, parentObjectName, StringComparison.Ordinal) || dependentQueries.ContainsValue(node.Attribute("data-moa-rowsourcefortablequery").Value))
			select node;
		foreach (XElement item in enumerable)
		{
			XmlUtilities.UpdateNodeAttribute(item, "data-moa-rowsourceprimarydisplayfield", key, value);
			XmlUtilities.UpdateNodeAttribute(item, "data-moa-rowsourcesecondarydisplayfield", key, value);
			XmlUtilities.UpdateNodeAttribute(item, "data-moa-rowsourceboundfield", key, value);
		}
		XmlUtilities.UpdateAttributeOfAllDescendents(rootNode, descendentName, "data-moa-linkchildfields", key, value);
		enumerable = from node in rootNode.Descendants(descendentName)
			where node.Attribute("data-moa-relateditemsdatasource") != null && (string.Equals(node.Attribute("data-moa-relateditemsdatasource").Value, parentObjectName, StringComparison.Ordinal) || dependentQueries.ContainsValue(node.Attribute("data-moa-relateditemsdatasource").Value))
			select node;
		foreach (XElement item2 in enumerable)
		{
			XmlUtilities.UpdateNodeAttribute(item2, "data-moa-relateditemsrelatedfield", key, value);
			XmlUtilities.UpdateNodeAttribute(item2, "data-moa-relateditemssortfield", key, value);
			XmlUtilities.UpdateNodeAttribute(item2, "data-moa-relateditemscalculationfield", key, value);
			IEnumerable<XAttribute> enumerable2 = item2.Attributes();
			foreach (XAttribute item3 in enumerable2)
			{
				if (item3.Name.ToString().StartsWith("data-moa-relateditemsfield", StringComparison.Ordinal) && string.Equals(item3.Value, key, StringComparison.Ordinal))
				{
					item3.Value = value;
				}
			}
		}
	}

	private void UpdateFormAttributesForColumnRenameInCurrentTable(XElement rootNode, XName descendentName, KeyValuePair<string, string> renamedColumn, Dictionary<int, string> dependentQueries, string parentObjectName)
	{
		XElement firstElementWithAttribute = XmlUtilities.GetFirstElementWithAttribute(rootNode, descendentName, "data-moa-recordsource");
		if (firstElementWithAttribute != null)
		{
			string value = firstElementWithAttribute.Attribute("data-moa-recordsource").Value;
			if (!string.IsNullOrEmpty(value) && !dependentQueries.ContainsValue(value) && !IsRecordSourceAnEmbeddedQuery(value, parentObjectName, dependentQueries) && !string.Equals(parentObjectName, value, StringComparison.Ordinal))
			{
				return;
			}
		}
		string key = renamedColumn.Key;
		string value2 = renamedColumn.Value;
		XmlUtilities.UpdateAttributeOfAllDescendents(rootNode, descendentName, "data-moa-sortfield", key, value2);
		XmlUtilities.UpdateAttributeOfAllDescendents(rootNode, descendentName, "data-moa-controlsource", key, value2);
		XmlUtilities.UpdateAttributeOfAllDescendents(rootNode, descendentName, "data-moa-groupby", key, value2);
		XmlUtilities.UpdateAttributeOfAllDescendents(rootNode, descendentName, "data-moa-calcfield", key, value2);
		XmlUtilities.UpdateAttributeOfAllDescendents(rootNode, descendentName, "data-moa-linkmasterfields", key, value2);
		XmlUtilities.UpdateAttributeOfAllDescendents(rootNode, descendentName, "data-moa-primary", key, value2);
		XmlUtilities.UpdateAttributeOfAllDescendents(rootNode, descendentName, "data-moa-secondary", key, value2);
		XmlUtilities.UpdateAttributeOfAllDescendents(rootNode, descendentName, "data-moa-thumb", key, value2);
		XmlUtilities.UpdateAttributeOfAllDescendents(rootNode, descendentName, "data-moa-datasheetcaption", key, value2);
		UpdateCaptionAttribute(rootNode, descendentName, renamedColumn);
	}

	private static bool IsFormType(string formtype)
	{
		if (!string.IsNullOrEmpty(formtype) && (string.Equals(formtype, "access.form", StringComparison.OrdinalIgnoreCase) || string.Equals(formtype, "access.listform", StringComparison.OrdinalIgnoreCase) || string.Equals(formtype, "access.previewdatasheetform", StringComparison.OrdinalIgnoreCase) || string.Equals(formtype, "access.datasheetform", StringComparison.OrdinalIgnoreCase) || string.Equals(formtype, "access.relateditemslistform", StringComparison.OrdinalIgnoreCase) || string.Equals(formtype, "access.surveyform", StringComparison.OrdinalIgnoreCase) || string.Equals(formtype, "access.responsivelayoutlistform", StringComparison.OrdinalIgnoreCase)))
		{
			return true;
		}
		return false;
	}

	private static string NormalizeNameString(string value)
	{
		if (value.IndexOf(" ", StringComparison.OrdinalIgnoreCase) > -1)
		{
			return EncodeSpacesInStringUtility.EncodeSpacesInString(value);
		}
		return value;
	}

	private bool IsRecordSourceAnEmbeddedQuery(string recordSource, string parentObjectName, Dictionary<int, string> dependentQueries)
	{
		foreach (AccessObject childObject in base.ChildObjects)
		{
			if (childObject.ObjectType != AccessObjectType.Query || !string.Equals(recordSource, childObject.Name, StringComparison.Ordinal))
			{
				continue;
			}
			XElement xElement = XmlUtilities.ParseWithoutValidation(childObject.Definition);
			XName elementName = XName.Get("Reference", xElement.Name.NamespaceName);
			IEnumerable<XElement> elementsWithName = XmlUtilities.GetElementsWithName(xElement, elementName);
			foreach (XElement item in elementsWithName)
			{
				if (item.Attribute("Source") != null && (string.Equals(item.Attribute("Source").Value, parentObjectName, StringComparison.OrdinalIgnoreCase) || dependentQueries.ContainsValue(item.Attribute("Source").Value)))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static Form CreateFromSchema(FormSchema schema)
	{
		Form form = new Form();
		form.Name = schema.Name;
		form.DefinitionNode = GetFormBody(schema.Definition);
		form.Definition = form.DefinitionNode.OuterXml;
		form.Description = string.Empty;
		return form;
	}

	internal static XmlNode GetFormBody(string viewDefinition)
	{
		XmlDocument xmlDocument = new XmlDocument();
		string empty = string.Empty;
		empty = HttpUtility.HtmlEncode("<?xml version=\"1.0\" encoding=\"UTF-8\"?><!DOCTYPE html PUBLIC \"-//W3C//DTD XHTML 1.0 Transitional//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd\"><html xmlns=\"http://www.w3.org/1999/xhtml\"><body unselectable=\"on\">" + viewDefinition + "</body></html>");
		empty = "<FormDef xmlns=\"http://schemas.microsoft.com/office/accessservices/2010/12/application\"><Html>" + empty + "</Html></FormDef>";
		using (XmlReader reader = XmlReader.Create(new StringReader(empty)))
		{
			xmlDocument.Load(reader);
		}
		return xmlDocument.DocumentElement;
	}
}
