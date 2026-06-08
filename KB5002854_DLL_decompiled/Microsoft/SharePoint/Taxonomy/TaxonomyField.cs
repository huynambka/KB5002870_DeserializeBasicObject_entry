using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization.Json;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Taxonomy.WebServices;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "0831C0F3-C1B9-4d8a-A339-0160F42257B4", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TaxonomyField : SPFieldLookup
{
	internal const string TAXONOMY_SINGLE_VALUE_TYPE = "TaxonomyFieldType";

	internal const string TAXONOMY_MULTI_VALUE_TYPE = "TaxonomyFieldTypeMulti";

	internal const string SSP_ID = "SspId";

	internal const string TERM_SET_ID = "TermSetId";

	internal const string ANCHOR_ID = "AnchorId";

	internal const string USER_CREATED = "UserCreated";

	internal const string OPEN = "Open";

	internal const string TEXT_FIELD = "TextField";

	internal const string IS_PATH_RENDERED = "IsPathRendered";

	internal const string TARGET_URL_TEMPLATE = "TargetTemplate";

	internal const string CREATE_VALUES_IN_EDIT_FORM = "CreateValuesInEditForm";

	internal const string IS_KEYWORD = "IsKeyword";

	internal const string FILTER_ASSEMBLY = "FilterAssemblyStrongName";

	internal const string FILTER_CLASS = "FilterClassName";

	internal const string FILTER_METHOD = "FilterMethodName";

	internal const string FILTER_JAVASCRIPT = "FilterJavascriptProperty";

	internal const string PATH = "Path";

	internal const string TERM = "Term";

	internal const string MUI_STRING = "$Resources:core,Language;";

	internal const string CATCH_ALL_DATA = "CatchAllData";

	internal const string CATCH_ALL_LABEL_DATA = "CatchAllDataLabel";

	internal const string CATCH_ALL_INTERNAL_NAME = "TaxCatchAll";

	internal const string CATCH_ALL_LABEL_INTERNAL_NAME = "TaxCatchAllLabel";

	internal const string KEYWORD_INTERNAL_NAME = "TaxKeyword";

	internal const string WSS_KEYWORD_INTERNAL_NAME = "Keywords";

	internal const string KEYWORD_HT_INTERNAL_NAME = "TaxKeywordTaxHTField";

	internal const string KEYWORD_GUID = "{23F27201-BEE3-471e-B2E7-B64FD8B7CA38}";

	internal const string TERM_ID_COLUMN = "IdForTerm";

	internal const string TERM_STORE_ID_COLUMN = "IdForTermStore";

	internal const string TERM_TITLE_COLUMN = "Title";

	internal const string TERM_SET_ID_COLUMN = "IdForTermSet";

	internal const string HIDDEN_TEXT_FIELD_INTERNAL_EXTENSION = "TaxHTField";

	internal const string HIDDEN_TEXT_FIELD_EXTENSION = "_";

	internal const string HIDDEN_LIST_ID = "TaxonomyHiddenList";

	private const string CREATED_TERM_SET_GROUP_NAME = "Termsets Created for a Column";

	private const string CREATED_TERM_SET_GROUP_PROPERTY = "Termsets Created for a Column";

	internal const string UNVALIDATED_GUID = "11111111-1111-1111-1111-111111111111";

	internal const string NEW_TERM_GUID = "22222222-2222-2222-2222-222222222222";

	internal const string SERVER_KEYWORDS_UPDATE = ";#";

	private const int MAX_PATH_LENGTH = 255;

	private const int FILTERING_PAGE_SIZE = 20;

	private const int DEFAULT_MERGED_TERM_LIMIT = 100;

	private const int DEFAULT_DESCENDENTS_LIMIT = 500;

	internal const int TP_E_VERSIONCONFLICT = -2130575339;

	internal const int TP_E_MD_VERSION_CONFLICT = -2130575305;

	private const string IsPublishingCatalogPropertyKey = "IsPublishingCatalog";

	private const string TrueString = "true";

	private static Guid s_gAnnotateTaxonomyFieldKillswitch = new Guid("F39B8E00-6A7A-4B6B-B69A-C95419CB846B");

	internal static Guid HashTagsFieldGuid = new Guid("333B1BC2-0532-4872-96F1-BBBDEAD35A56");

	internal static Guid HashTagsHTFieldId = new Guid("790722E8-F13C-4F84-90B2-36161BFE7873");

	private static Dictionary<int, Dictionary<string, Dictionary<string, string>>> newFieldProperties;

	private Guid sspId;

	private Guid termSetId;

	private Guid anchorId;

	private bool userCreated;

	private bool open;

	private Guid textField = Guid.Empty;

	private bool isPathRendered;

	private bool isKeyword;

	private string targetTemplate;

	private bool createValuesInEditForm;

	private SPFieldCollection fieldsCollection;

	private Dictionary<string, object> fieldSchema;

	private TermStore keywordsTermStore;

	private TaxonomySession taxonomySession;

	internal static readonly Guid INVALID_GUID = Guid.Empty;

	internal static readonly Guid KillSwitches_CsrFieldSchemaPerf = new Guid("6A23739D-5B0E-4581-AC44-DEDBDE3733C5");

	private static ThreadSafeDictionary<Guid, Guid> lookupListIDs = new ThreadSafeDictionary<Guid, Guid>();

	private static Guid catalogPublishingFeatureId = new Guid("151D22D9-95A8-4904-A0A3-22E4DB85D1E0");

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	public override SPMobileBaseFieldControl FieldRenderingMobileControl => (SPMobileBaseFieldControl)(object)new MobileTaxonomyField();

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override object DefaultValueTyped
	{
		get
		{
			if (((SPField)this).DefaultValue != null && (((SPField)this).DefaultValue == null || !string.IsNullOrEmpty(((SPField)this).DefaultValue)))
			{
				if (((SPFieldLookup)this).AllowMultipleValues)
				{
					return new TaxonomyFieldValueCollection(((SPField)this).DefaultValue, (SPField)(object)this);
				}
				return new TaxonomyFieldValue(((SPField)this).DefaultValue, this);
			}
			return null;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override bool AllowMultipleValues
	{
		get
		{
			return ((SPFieldLookup)this).AllowMultipleValues;
		}
		set
		{
			((SPFieldLookup)this).AllowMultipleValues = value;
			if (value)
			{
				((SPField)this).TypeAsString = "TaxonomyFieldTypeMulti";
			}
			else
			{
				((SPField)this).TypeAsString = "TaxonomyFieldType";
			}
		}
	}

	public override Type FieldValueType
	{
		get
		{
			if (!((SPFieldLookup)this).AllowMultipleValues)
			{
				return typeof(TaxonomyFieldValue);
			}
			return typeof(TaxonomyFieldValueCollection);
		}
	}

	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl val = (BaseFieldControl)(object)new TaxonomyFieldControl();
			((FieldMetadata)val).FieldName = ((SPField)this).InternalName;
			return val;
		}
	}

	public override string JSLink => "SP.UI.Taxonomy.js|SP.UI.Rte.js(d)|SP.Taxonomy.js(d)|ScriptForWebTaggingUI.js(d)";

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid SspId
	{
		get
		{
			if (IsKeyword)
			{
				if (!SPKillSwitch.IsActivated(KillSwitches_CsrFieldSchemaPerf, "3/23/2016", "WEX_TaxonomyFieldCsrFieldSchemaPerf_OM2907592"))
				{
					if (KeywordsTermStore == null)
					{
						return Guid.Empty;
					}
					return KeywordsTermStore.Id;
				}
				try
				{
					TaxonomySession taxonomySession = new TaxonomySession(Site);
					return taxonomySession.DefaultKeywordsTermStore?.Id ?? Guid.Empty;
				}
				catch (ArgumentException)
				{
					return Guid.Empty;
				}
				catch (SPException)
				{
					return Guid.Empty;
				}
				catch (Exception)
				{
					return Guid.Empty;
				}
			}
			return sspId;
		}
		set
		{
			if (((SPField)this).Id == Guid.Empty)
			{
				SaveNewFieldProperty("SspId", value.ToString());
			}
			sspId = value;
		}
	}

	public static char TaxonomyGuidLabelDelimiter => '|';

	public static char TaxonomyMultipleTermDelimiter => ';';

	public static char TaxonomyTermPathDelimiter => ';';

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid TermSetId
	{
		get
		{
			if (IsKeyword)
			{
				if (!SPKillSwitch.IsActivated(KillSwitches_CsrFieldSchemaPerf, "5/19/2016", "WEX_TaxonomyFieldCsrFieldSchemaPerf_OM2907592"))
				{
					if (KeywordsTermStore == null || KeywordsTermStore.KeywordsTermSet == null)
					{
						return Guid.Empty;
					}
					return KeywordsTermStore.KeywordsTermSet.Id;
				}
				try
				{
					TaxonomySession taxonomySession = new TaxonomySession(Site);
					TermStore defaultKeywordsTermStore = taxonomySession.DefaultKeywordsTermStore;
					if (defaultKeywordsTermStore != null && defaultKeywordsTermStore.KeywordsTermSet != null)
					{
						return defaultKeywordsTermStore.KeywordsTermSet.Id;
					}
					return Guid.Empty;
				}
				catch (ArgumentException)
				{
					return Guid.Empty;
				}
				catch (SPException)
				{
					return Guid.Empty;
				}
			}
			return termSetId;
		}
		set
		{
			if (((SPField)this).Id == Guid.Empty)
			{
				SaveNewFieldProperty("TermSetId", value.ToString());
			}
			termSetId = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid AnchorId
	{
		get
		{
			return anchorId;
		}
		set
		{
			if (((SPField)this).Id == Guid.Empty)
			{
				SaveNewFieldProperty("AnchorId", value.ToString());
			}
			anchorId = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool UserCreated
	{
		get
		{
			return userCreated;
		}
		set
		{
			if (((SPField)this).Id == Guid.Empty)
			{
				SaveNewFieldProperty("UserCreated", value.ToString());
			}
			userCreated = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool Open
	{
		get
		{
			return open;
		}
		set
		{
			if (((SPField)this).Id == Guid.Empty)
			{
				SaveNewFieldProperty("Open", value.ToString());
			}
			open = value;
		}
	}

	[ClientCallableProperty(SetProperty = false, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public Guid TextField
	{
		get
		{
			if (isKeyword)
			{
				return new Guid("{1390a86a-23da-45f0-8efe-ef36edadfb39}");
			}
			return textField;
		}
		set
		{
			textField = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsTermSetValid => ValidateTermSetId(TermSetId);

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsAnchorValid
	{
		get
		{
			if (!SPKillSwitch.IsActivated(KillSwitches_CsrFieldSchemaPerf, "5/19/2016", "WEX_TaxonomyFieldCsrFieldSchemaPerf_OM2907592"))
			{
				if (IsKeyword || AnchorId == Guid.Empty)
				{
					return true;
				}
				try
				{
					TermStore termStore = TaxonomySession.TermStores[SspId];
					TermSet termSet = termStore.GetTermSet(termSetId);
					if (termSet != null)
					{
						Term term = termSet.GetTerm(anchorId);
						return term != null;
					}
					return false;
				}
				catch (ArgumentOutOfRangeException)
				{
					return false;
				}
			}
			if (isKeyword || anchorId == Guid.Empty)
			{
				return true;
			}
			try
			{
				TaxonomySession taxonomySession = new TaxonomySession(Site);
				TermStore termStore2 = taxonomySession.TermStores[SspId];
				TermSet termSet2 = termStore2.GetTermSet(termSetId);
				if (termSet2 != null)
				{
					Term term2 = termSet2.GetTerm(anchorId);
					return term2 != null;
				}
				return false;
			}
			catch (ArgumentOutOfRangeException)
			{
				return false;
			}
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string TargetTemplate
	{
		get
		{
			return targetTemplate;
		}
		set
		{
			if (((SPField)this).Id == Guid.Empty)
			{
				SaveNewFieldProperty("TargetTemplate", value);
			}
			targetTemplate = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool CreateValuesInEditForm
	{
		get
		{
			return createValuesInEditForm;
		}
		set
		{
			if (((SPField)this).Id == Guid.Empty)
			{
				SaveNewFieldProperty("CreateValuesInEditForm", value.ToString());
			}
			createValuesInEditForm = value;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsPathRendered
	{
		get
		{
			return isPathRendered;
		}
		set
		{
			if (((SPField)this).Id == Guid.Empty)
			{
				SaveNewFieldProperty("IsPathRendered", value.ToString());
			}
			if (value)
			{
				((SPFieldLookup)this).LookupField = "Path$Resources:core,Language;";
			}
			else
			{
				((SPFieldLookup)this).LookupField = "Term$Resources:core,Language;";
			}
			isPathRendered = value;
		}
	}

	internal SPList List => ((SPField)this).ParentList;

	internal SPWeb Web
	{
		get
		{
			if (Fields != null && Fields.Web != null)
			{
				return Fields.Web;
			}
			return null;
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool IsKeyword
	{
		get
		{
			if (!isKeyword)
			{
				return ((SPField)this).Id == new Guid("{23F27201-BEE3-471e-B2E7-B64FD8B7CA38}");
			}
			return true;
		}
		internal set
		{
			if (value)
			{
				((SPFieldLookup)this).AllowMultipleValues = true;
				Open = true;
			}
			if (((SPField)this).Id == Guid.Empty)
			{
				SaveNewFieldProperty("IsKeyword", value.ToString());
			}
			isKeyword = value;
		}
	}

	private SPFieldCollection Fields => fieldsCollection;

	private SPSite Site
	{
		get
		{
			if (Fields != null && Fields.Web != null && Fields.Web.Site != null)
			{
				return fieldsCollection.Web.Site;
			}
			return null;
		}
	}

	private static int ConnectionId => Thread.CurrentThread.GetHashCode();

	private static Dictionary<int, Dictionary<string, Dictionary<string, string>>> NewFieldPropertyAccesor
	{
		get
		{
			if (newFieldProperties == null)
			{
				newFieldProperties = new Dictionary<int, Dictionary<string, Dictionary<string, string>>>();
			}
			return newFieldProperties;
		}
	}

	private TaxonomySession TaxonomySession
	{
		get
		{
			if (taxonomySession == null)
			{
				try
				{
					taxonomySession = new TaxonomySession(Site);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18985882u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Unable to create Taxonomy session for site {0}: {1}, StackTrace: {2}", (Site != null) ? Site.Url : "<null>", ex.ToString(), ex.StackTrace);
				}
			}
			return taxonomySession;
		}
	}

	private TermStore KeywordsTermStore
	{
		get
		{
			if (keywordsTermStore == null)
			{
				try
				{
					if (TaxonomySession != null)
					{
						keywordsTermStore = TaxonomySession.DefaultKeywordsTermStore;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(18985883u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Unable to get keywords term store {0}: {1}, StackTrace: {2}", (Site != null) ? Site.Url : "<null>", ex.ToString(), ex.StackTrace);
				}
			}
			return keywordsTermStore;
		}
	}

	public TaxonomyField(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
		Initialize(fields);
	}

	public TaxonomyField(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
		Initialize(fields);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		if (value is TaxonomyFieldValue taxonomyFieldValue)
		{
			return taxonomyFieldValue.Label;
		}
		if (value is TaxonomyFieldValueCollection taxonomyFieldValueCollection)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (TaxonomyFieldValue item in taxonomyFieldValueCollection)
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(';');
				}
				stringBuilder.Append(((SPField)this).GetFieldValueAsText((object)item));
			}
			return stringBuilder.ToString();
		}
		ULS.SendTraceTag(829978486u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Unknown object passed to GetFieldValueAsText");
		throw new ArgumentException();
	}

	public override string RenderFieldValueAsJson(object value)
	{
		string text = null;
		if (value != null)
		{
			object fieldValue = ((SPField)this).GetFieldValue(value.ToString());
			if (fieldValue != null)
			{
				((SPField)this).GetValidatedString(fieldValue);
				byte[] array = null;
				if (((SPFieldLookup)this).AllowMultipleValues)
				{
					if (fieldValue is TaxonomyFieldValueCollection graph)
					{
						using MemoryStream memoryStream = new MemoryStream();
						DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(TaxonomyFieldValueCollection));
						dataContractJsonSerializer.WriteObject(memoryStream, graph);
						array = memoryStream.ToArray();
					}
				}
				else if (fieldValue is TaxonomyFieldValue graph2)
				{
					using MemoryStream memoryStream2 = new MemoryStream();
					DataContractJsonSerializer dataContractJsonSerializer2 = new DataContractJsonSerializer(typeof(TaxonomyFieldValueCollection));
					dataContractJsonSerializer2.WriteObject(memoryStream2, graph2);
					array = memoryStream2.ToArray();
				}
				text = Encoding.UTF8.GetString(array, 0, array.Length);
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "\"\"";
		}
		return text;
	}

	public override object ValidateAndParseValue(SPListItem item, string value)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		CommonUtilities.ConfirmNotNull(item, "item");
		if (string.IsNullOrEmpty(value))
		{
			if (((SPField)this).Required)
			{
				throw new SPFieldValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredField", new object[0]));
			}
			if (((SPFieldLookup)this).AllowMultipleValues)
			{
				SetFieldValue(item, new TaxonomyFieldValueCollection((SPField)(object)this));
			}
			else
			{
				SetFieldValue(item, new TaxonomyFieldValue((SPField)(object)this));
			}
		}
		else
		{
			string text;
			using (TaxonomyWebTaggingControl taxonomyWebTaggingControl = new TaxonomyWebTaggingControl())
			{
				taxonomyWebTaggingControl.ScopeToField(this);
				taxonomyWebTaggingControl.Text = value;
				if (!taxonomyWebTaggingControl.Validate(out var reason))
				{
					throw new SPFieldValueException(item, (SPField)(object)this, reason);
				}
				text = taxonomyWebTaggingControl.Text;
			}
			if (((SPFieldLookup)this).AllowMultipleValues)
			{
				TaxonomyFieldValueCollection taxonomyFieldValueCollection = new TaxonomyFieldValueCollection((SPField)(object)this);
				taxonomyFieldValueCollection.PopulateFromLabelGuidPairs(text);
				SetFieldValue(item, taxonomyFieldValueCollection);
			}
			else
			{
				TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)this);
				taxonomyFieldValue.PopulateFromLabelGuidPair(text);
				SetFieldValue(item, taxonomyFieldValue);
			}
		}
		return item[((SPField)this).Id];
	}

	public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if (item == null || (int)mode == 0)
		{
			return string.Empty;
		}
		if ((int)mode == 1)
		{
			return ((SPField)this).GetFieldValueAsText(item[((SPField)this).InternalName]);
		}
		if ((int)mode == 2)
		{
			return item[((SPField)this).InternalName]?.ToString();
		}
		return ((SPField)this).DefaultValueTyped.ToString();
	}

	public override object GetFieldValue(string value)
	{
		if (((SPFieldLookup)this).AllowMultipleValues)
		{
			if (IsKeyword && !string.IsNullOrEmpty(value) && value.Equals(";#"))
			{
				return value;
			}
			return InternalGetFieldValueAsTaxonomyFieldValueCollection(value);
		}
		return InternalGetFieldValueAsTaxonomyFieldValue(value);
	}

	public override void AnnotateField(XmlNode fieldRefNode)
	{
		((SPFieldLookup)this).AnnotateField(fieldRefNode);
		if (!SPKillSwitch.IsActivated(s_gAnnotateTaxonomyFieldKillswitch, "03/23/2017", "AnnotateTaxonomyFieldKillswitch"))
		{
			SPFieldUtility.AddAttributeNode(fieldRefNode, "SspId", SspId.ToString());
			SPFieldUtility.AddAttributeNode(fieldRefNode, "TermSetId", TermSetId.ToString());
			SPFieldUtility.AddAttributeNode(fieldRefNode, "AnchorId", AnchorId.ToString());
		}
	}

	private TaxonomyFieldValueCollection InternalGetFieldValueAsTaxonomyFieldValueCollection(string value)
	{
		if (string.IsNullOrEmpty(value) || value.Contains(";#"))
		{
			return new TaxonomyFieldValueCollection(value, (SPField)(object)this);
		}
		TaxonomyFieldValueCollection taxonomyFieldValueCollection = new TaxonomyFieldValueCollection((SPField)(object)this);
		taxonomyFieldValueCollection.PopulateFromLabelGuidPairs(value);
		TaxonomyFieldValueCollection taxonomyFieldValueCollection2 = new TaxonomyFieldValueCollection((SPField)(object)this);
		foreach (TaxonomyFieldValue item in taxonomyFieldValueCollection)
		{
			taxonomyFieldValueCollection2.Add(ValidateTaxonomyFieldValue(item));
		}
		return taxonomyFieldValueCollection2;
	}

	private TaxonomyFieldValue InternalGetFieldValueAsTaxonomyFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value) || value.Contains(";#"))
		{
			return new TaxonomyFieldValue(value, this);
		}
		TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)this, throwException: false);
		taxonomyFieldValue.PopulateFromLabelGuidPair(value);
		return ValidateTaxonomyFieldValue(taxonomyFieldValue);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TaxonomyFieldValue GetFieldValueAsTaxonomyFieldValue(string value)
	{
		return InternalGetFieldValueAsTaxonomyFieldValue(value);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal TaxonomyFieldValueCollection GetFieldValueAsTaxonomyFieldValueCollection(string value)
	{
		if (((SPFieldLookup)this).AllowMultipleValues)
		{
			return InternalGetFieldValueAsTaxonomyFieldValueCollection(value);
		}
		throw new InvalidOperationException(Resources.GetString("ErrorTaxFieldDoesNotAllowingMultipleValues"));
	}

	public void SetFieldValue(SPListItem item, Term term)
	{
		SetFieldValue(item, term, -1);
	}

	[ClientCallable(Name = "SetFieldValueByTerm", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void SetFieldValue(SPListItem item, Term term, int lcid)
	{
		if (item != null && term != null)
		{
			if (((SPFieldLookup)this).AllowMultipleValues)
			{
				Collection<Term> collection = new Collection<Term>();
				collection.Add(term);
				SetFieldValue(item, collection, lcid);
			}
			else
			{
				int effectiveLcid = GetEffectiveLcid(lcid, term.TermStore);
				string text = term.GetDefaultLabel(effectiveLcid) + TaxonomyGuidLabelDelimiter + term.Id;
				TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)this);
				taxonomyFieldValue.PopulateFromLabelGuidPair(text);
				SetFieldValue(item, taxonomyFieldValue);
			}
			return;
		}
		throw new ArgumentException();
	}

	public void SetFieldValue(SPListItem item, TermCollection terms)
	{
		CommonUtilities.ConfirmNotNull(terms, "terms");
		SetFieldValue(item, terms.InternalCollection);
	}

	public void SetFieldValue(SPListItem item, ICollection<Term> terms)
	{
		SetFieldValue(item, terms, -1);
	}

	[ClientCallable(Name = "SetFieldValueByTermCollection", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void SetFieldValue(SPListItem item, TermCollection terms, int lcid)
	{
		CommonUtilities.ConfirmNotNull(terms, "terms");
		SetFieldValue(item, terms.InternalCollection, lcid);
	}

	[ClientCallable(Name = "SetFieldValueByCollection", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal void SetFieldValueCsom(SPListItem item, Collection<Term> terms, int lcid)
	{
		SetFieldValue(item, terms, lcid);
	}

	public void SetFieldValue(SPListItem item, ICollection<Term> terms, int lcid)
	{
		if (((SPFieldLookup)this).AllowMultipleValues && terms != null && item != null)
		{
			TaxonomyFieldValueCollection taxonomyFieldValueCollection = new TaxonomyFieldValueCollection((SPField)(object)this);
			foreach (Term term in terms)
			{
				if (term != null)
				{
					int effectiveLcid = GetEffectiveLcid(lcid, term.TermStore);
					string text = term.GetDefaultLabel(effectiveLcid) + TaxonomyGuidLabelDelimiter + term.Id;
					TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)this);
					taxonomyFieldValue.PopulateFromLabelGuidPair(text);
					taxonomyFieldValueCollection.Add(taxonomyFieldValue);
				}
			}
			SetFieldValue(item, taxonomyFieldValueCollection);
			return;
		}
		throw new ArgumentException();
	}

	[ClientCallable(Name = "SetFieldValueByValue", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void SetFieldValue(SPListItem item, TaxonomyFieldValue taxValue)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (taxValue == null)
		{
			throw new ArgumentNullException("taxValue");
		}
		TouchAllTaxonomyColumns(item);
		item[((SPField)this).Id] = ((SPField)this).GetValidatedString((object)taxValue);
		item[TextField] = taxValue.ToString();
		ULS.SendTraceTag(3541057u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, string.Concat("FeatureUsageEvent: Item \"", ((SPItem)item).ID, "\" has its taxonomy field \"", ((SPField)this).Id, "\" set to: ", item[((SPField)this).Id]));
		SPUserEngagement.WriteLog("Taxonomy_SetSingleFieldValue", (Dictionary<string, object>)null);
	}

	private static void TouchAllTaxonomyColumns(SPListItem item)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		foreach (SPField item2 in (SPBaseCollection)((SPItem)item).Fields)
		{
			SPField val = item2;
			if (val is TaxonomyField taxonomyField)
			{
				try
				{
					item[((SPField)taxonomyField).Id] = item[((SPField)taxonomyField).Id];
					item[taxonomyField.TextField] = item[taxonomyField.TextField];
				}
				catch (ArgumentException innerException)
				{
					throw new ArgumentOutOfRangeException(Resources.GetString("AllFieldsNotFetched"), innerException);
				}
			}
		}
	}

	[ClientCallable(Name = "SetFieldValueByValueCollection", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void SetFieldValue(SPListItem item, TaxonomyFieldValueCollection taxValueCollection)
	{
		if (!((SPFieldLookup)this).AllowMultipleValues)
		{
			throw new NotSupportedException();
		}
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (taxValueCollection == null)
		{
			throw new ArgumentNullException("taxValueCollection");
		}
		TouchAllTaxonomyColumns(item);
		if (IsKeyword)
		{
			item[((SPField)this).Id] = ";#";
		}
		else
		{
			item[((SPField)this).Id] = ((SPField)this).GetValidatedString((object)taxValueCollection);
		}
		item[TextField] = taxValueCollection.ToString();
		ULS.SendTraceTag(3541058u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, string.Concat("FeatureUsageEvent: Item \"", ((SPItem)item).ID, "\" has its taxonomy field \"", ((SPField)this).Id, "\" set to: ", item[((SPField)this).Id]));
		SPUserEngagement.WriteLog("Taxonomy_SetMultiFieldValue", (Dictionary<string, object>)null);
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override string GetFieldValueAsHtml(object value)
	{
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		if (value == null)
		{
			return string.Empty;
		}
		string text = value as string;
		StringBuilder stringBuilder = new StringBuilder();
		if (((SPFieldLookup)this).AllowMultipleValues)
		{
			if (value is TaxonomyFieldValueCollection taxonomyFieldValueCollection)
			{
				bool flag = true;
				foreach (TaxonomyFieldValue item in taxonomyFieldValueCollection)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append("; ");
					}
					stringBuilder.Append(item.Label);
				}
			}
			else if (text != null)
			{
				try
				{
					SPFieldLookupValueCollection val = new SPFieldLookupValueCollection(text);
					bool flag2 = true;
					foreach (SPFieldLookupValue item2 in (List<SPFieldLookupValue>)(object)val)
					{
						if (flag2)
						{
							flag2 = false;
						}
						else
						{
							stringBuilder.Append("; ");
						}
						stringBuilder.Append(SPHttpUtility.HtmlEncode(item2.LookupValue));
					}
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(829978487u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Value used for display was not a string but not formed as a multi lookup");
					if (value != null)
					{
						stringBuilder.Append(value.ToString());
					}
				}
			}
			else
			{
				ULS.SendTraceTag(845511010u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Value used for display was not a taxonomy field value collection");
				if (value != null)
				{
					stringBuilder.Append(value.ToString());
				}
			}
		}
		else if (value is TaxonomyFieldValue taxonomyFieldValue)
		{
			stringBuilder.Append(taxonomyFieldValue.Label);
		}
		else if (text != null)
		{
			try
			{
				SPFieldLookupValue val2 = new SPFieldLookupValue(text);
				stringBuilder.Append(SPHttpUtility.HtmlEncode(val2.LookupValue));
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(845511011u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Value used for display was not a string not formatted as a lookup");
				stringBuilder.Append(text);
			}
		}
		else
		{
			ULS.SendTraceTag(845511012u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Value used for display was not a taxonomy field value");
			if (value != null)
			{
				stringBuilder.Append(value.ToString());
			}
		}
		return stringBuilder.ToString();
	}

	internal TaxonomyFieldValue GetOrResolveUnvalidatedTaxonomyFieldvalue(TaxonomyFieldValue taxValue)
	{
		if (taxValue.TermGuid != "11111111-1111-1111-1111-111111111111")
		{
			throw new ArgumentException(Resources.GetString("ErrorTermAreadyValidated"), "taxValue.TermGuid");
		}
		TaxonomyFieldValue taxonomyFieldValue = null;
		TaxonomySession taxonomySession = new TaxonomySession(Site);
		TermStore termStore = null;
		termStore = ((!IsKeyword && !(TermSetId == SharedTermStore.HashTagsTermSetId)) ? taxonomySession.TermStores[SspId] : taxonomySession.DefaultKeywordsTermStore);
		TermCollection termCollection = null;
		if (IsKeyword)
		{
			termCollection = taxonomySession.GetTerms(taxValue.Label, -2, defaultLabelOnly: false, StringMatchOption.ExactMatch, 2, trimUnavailable: true, trimDeprecated: true);
		}
		else if (termStore != null)
		{
			termCollection = termStore.GetTerms(taxValue.Label, termStore.WorkingLanguage, defaultLabelOnly: false, StringMatchOption.ExactMatch, 2, trimUnavailable: true, trimDeprecated: true, excludeKeyword: false);
		}
		if (termCollection != null)
		{
			if (termCollection.Count == 1)
			{
				TaxonomyFieldValue taxonomyFieldValue2 = new TaxonomyFieldValue((SPField)(object)this);
				taxonomyFieldValue2.Label = termCollection[0].GetDefaultLabel(termCollection[0].TermStore.WorkingLanguage);
				taxonomyFieldValue2.TermGuid = termCollection[0].Id.ToString();
				taxonomyFieldValue = ValidateTaxonomyFieldValue(taxonomyFieldValue2);
			}
			else if (termCollection.Count > 1)
			{
				taxonomyFieldValue = GetUnvalidatedTaxonomyFieldValue(taxValue.Label);
			}
			else if (termStore != null)
			{
				try
				{
					Term term = termStore.KeywordsTermSet.CreateTerm(taxValue.Label, termStore.WorkingLanguage);
					termStore.CommitAll();
					taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)this);
					taxonomyFieldValue.Label = taxValue.Label;
					taxonomyFieldValue.TermGuid = term.Id.ToString();
					taxonomyFieldValue.WssId = AddTaxonomyGuidToWss(Site, term, isKeywordField: true);
				}
				catch (InvalidOperationException)
				{
					taxonomyFieldValue = GetUnvalidatedTaxonomyFieldValue(taxValue.Label);
				}
			}
			else
			{
				taxonomyFieldValue = GetUnvalidatedTaxonomyFieldValue(taxValue.Label);
			}
		}
		return taxonomyFieldValue;
	}

	internal TaxonomyFieldValue GetUnvalidatedTaxonomyFieldValue(string label)
	{
		TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue((SPField)(object)this);
		taxonomyFieldValue.Label = label;
		taxonomyFieldValue.TermGuid = "11111111-1111-1111-1111-111111111111";
		taxonomyFieldValue.WssId = AddInvalidTermToHiddenList(taxonomyFieldValue);
		return taxonomyFieldValue;
	}

	internal TaxonomyFieldValue ValidateTaxonomyFieldValue(TaxonomyFieldValue taxFieldValue)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(taxFieldValue.Label) && string.IsNullOrEmpty(taxFieldValue.TermGuid))
		{
			return null;
		}
		Guid termId;
		try
		{
			termId = new Guid(taxFieldValue.TermGuid);
		}
		catch (FormatException ex)
		{
			throw new SPFieldValidationException(Resources.GetString("ErrorGuidForTermDidNotResolve"), (Exception)ex);
		}
		if (taxFieldValue.TermGuid == "11111111-1111-1111-1111-111111111111")
		{
			if (string.IsNullOrEmpty(taxFieldValue.Label))
			{
				if (taxFieldValue.WssId == -1)
				{
					return null;
				}
				return taxFieldValue;
			}
			return GetOrResolveUnvalidatedTaxonomyFieldvalue(taxFieldValue);
		}
		if (taxFieldValue.WssId == -1)
		{
			ULS.SendTraceTag(829978678u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Trying to validate WssId because it is unknown for the current value");
			if (GetWssIdsOfTerm(IsKeyword ? Guid.Empty : SspId, termId, out var itemIds))
			{
				taxFieldValue.WssId = itemIds[0];
			}
			else
			{
				TaxonomySession taxonomySession = new TaxonomySession(Site);
				Term term = null;
				try
				{
					TermStore termStore = ((!IsKeyword && !(TermSetId == SharedTermStore.HashTagsTermSetId)) ? taxonomySession.TermStores[SspId] : taxonomySession.DefaultKeywordsTermStore);
					if (IsKeyword)
					{
						term = taxonomySession.GetTerm(termId);
					}
					else if (termStore != null)
					{
						term = termStore.GetTerm(termSetId, termId);
					}
					if (term == null)
					{
						ULS.SendTraceTag(829978679u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The term could not be found in the termstore");
						throw new SPFieldValidationException(Resources.GetString("ErrorGuidForTermDidNotResolve"));
					}
					taxFieldValue.WssId = AddTaxonomyGuidToWss(Fields.Web.Site, term, IsKeyword);
				}
				catch (ArgumentOutOfRangeException ex2)
				{
					throw new SPFieldValidationException(Resources.GetString("ErrorGuidForTermDidNotResolve"), (Exception)ex2);
				}
			}
		}
		return taxFieldValue;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override string GetValidatedString(object value)
	{
		if (((SPFieldLookup)this).AllowMultipleValues)
		{
			SPFieldLookupValueCollection val = (SPFieldLookupValueCollection)((value is SPFieldLookupValueCollection) ? value : null);
			if (val != null)
			{
				value = new TaxonomyFieldValueCollection(((object)val).ToString(), (SPField)(object)this);
			}
			if (value is TaxonomyFieldValueCollection taxFieldCollection)
			{
				return ValidMultiTaxonomyFieldValue(taxFieldCollection);
			}
			if (IsKeyword)
			{
				string text = value as string;
				if (!string.IsNullOrEmpty(text) && text.Equals(";#"))
				{
					return text;
				}
			}
			ULS.SendTraceTag(845511013u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Trying to get a validated string on an unknwon object type: {0}", value);
			return string.Empty;
		}
		if (value is TaxonomyFieldValue taxFieldValue)
		{
			return ValidTaxonomyFieldValue(taxFieldValue);
		}
		if (value is int num)
		{
			TaxonomyFieldValue taxFieldValue2 = new TaxonomyFieldValue(num.ToString(CultureInfo.InvariantCulture), this);
			return ValidTaxonomyFieldValue(taxFieldValue2);
		}
		ULS.SendTraceTag(829978488u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Trying to get a validated string on an unknwon object type: {0}", value);
		return string.Empty;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public override void Update()
	{
		((SPField)this).SetCustomProperty("SspId", (object)SspId.ToString());
		((SPField)this).SetCustomProperty("AnchorId", (object)AnchorId.ToString());
		((SPField)this).SetCustomProperty("UserCreated", (object)UserCreated);
		((SPField)this).SetCustomProperty("Open", (object)Open);
		((SPField)this).SetCustomProperty("TextField", (object)TextField.ToString("B"));
		((SPField)this).SetCustomProperty("IsPathRendered", (object)IsPathRendered);
		((SPField)this).SetCustomProperty("CreateValuesInEditForm", (object)CreateValuesInEditForm);
		((SPField)this).SetCustomProperty("TargetTemplate", (object)TargetTemplate);
		((SPField)this).SetCustomProperty("IsKeyword", (object)IsKeyword);
		if (!IsKeyword)
		{
			((SPField)this).SetCustomProperty("TermSetId", (object)TermSetId.ToString());
			((SPField)this).SetCustomProperty("FilterAssemblyStrongName", (object)Assembly.GetExecutingAssembly().FullName);
			((SPField)this).SetCustomProperty("FilterClassName", (object)((object)this).GetType().ToString());
			((SPField)this).SetCustomProperty("FilterMethodName", (object)"GetFilteringHtml");
			((SPField)this).SetCustomProperty("FilterJavascriptProperty", (object)"FilteringJavascript");
		}
		else
		{
			((SPField)this).SetCustomProperty("TermSetId", (object)Guid.Empty.ToString());
		}
		((SPField)this).Update();
	}

	private void OnAddedToList(SPList list)
	{
		bool allowUnsafeUpdates = list.ParentWeb.AllowUnsafeUpdates;
		try
		{
			ULS.SendTraceTag(1634165303u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adding hidden text field to list from content type");
			try
			{
				SPField val = list.Fields[TextField];
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1634165304u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Hidden list column for taxonomy field did not exist");
				AddHiddenTextField(list.Fields);
			}
			try
			{
				SPField val2 = list.Fields[new Guid("{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}")];
			}
			catch (ArgumentException)
			{
				try
				{
					SPField val = list.ParentWeb.Fields[new Guid("{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}")];
					list.Fields.Add(val);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1634165305u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Taxonomy Catch All Field did not exist in the site columns");
				}
			}
		}
		finally
		{
			list.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	public override void OnDeletingFromContentType(SPContentType contentType)
	{
		((SPField)this).OnDeletingFromContentType(contentType);
		if (contentType != null)
		{
			contentType.FieldLinks.Delete(TextField);
		}
	}

	public override void OnAddingToContentType(SPContentType contentType)
	{
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Invalid comparison between Unknown and I4
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Expected O, but got Unknown
		((SPField)this).OnAddingToContentType(contentType);
		ULS.SendTraceTag(829978489u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adding hidden text field to content type");
		if (contentType != null)
		{
			if (contentType.ParentWeb != null && contentType.ParentWeb.AvailableFields != null && contentType.FieldLinks != null)
			{
				SPField val = null;
				if (contentType.ParentList != null && !contentType.ParentList.AllowContentTypes)
				{
					OnAddedToList(contentType.ParentList);
					return;
				}
				try
				{
					val = contentType.ParentWeb.AvailableFields[TextField];
				}
				catch (ArgumentException)
				{
					if (contentType.ParentList != null)
					{
						try
						{
							val = contentType.ParentList.Fields[TextField];
						}
						catch (ArgumentException)
						{
						}
					}
					if (val == null)
					{
						ULS.SendTraceTag(846231863u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Hidden site column for taxonomy field did not exist");
						string text = AddHiddenTextField(contentType.ParentWeb.Fields);
						val = contentType.ParentWeb.Fields.GetFieldByInternalName(text);
					}
				}
				if (!SPKillSwitch.IsActivated(new Guid("5985AC52-571B-48F0-8685-9CA1418DB5D3"), "8/18/2016", "WEX_Taxonomy_OM3124428") && (val == null || (int)val.Type != 3))
				{
					ULS.SendTraceTag(19928926u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Field to add was null or had wrong SPFieldType");
					throw new ArgumentOutOfRangeException("contentType");
				}
				if (contentType.FieldLinks[val.Id] == null)
				{
					contentType.FieldLinks.Add(new SPFieldLink(val));
				}
				if (contentType.FieldLinks[new Guid("{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}")] == null)
				{
					try
					{
						val = contentType.ParentWeb.AvailableFields[new Guid("{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}")];
						contentType.FieldLinks.Add(new SPFieldLink(val));
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(943027047u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Taxonomy Catch All Field did not exist in the site columns");
					}
				}
			}
			else
			{
				ULS.SendTraceTag(1668184372u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Content not initialized properly OnAddedToContentType");
			}
		}
		else
		{
			ULS.SendTraceTag(895903083u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Content type was null OnAddedToContentType");
		}
	}

	private string AddHiddenTextField(SPFieldCollection fields)
	{
		int num = 0;
		while (fields.ContainsField(((SPField)this).Title + "_" + num.ToString(CultureInfo.InvariantCulture)))
		{
			num = checked(num + 1);
		}
		if (((SPField)this).Id == HashTagsFieldGuid)
		{
			textField = HashTagsHTFieldId;
		}
		else if (textField == Guid.Empty)
		{
			textField = Guid.NewGuid();
		}
		string displayName;
		string text;
		if (IsKeyword)
		{
			displayName = "TaxKeywordTaxHTField";
			text = "TaxKeywordTaxHTField";
		}
		else
		{
			displayName = ((SPField)this).Title + "_" + num.ToString(CultureInfo.InvariantCulture);
			text = ((SPField)this).Id.ToString("N");
			if (text[0] >= '0' && text[0] <= '9')
			{
				Regex regex = new Regex(text[0].ToString());
				text = regex.Replace(text, ((char)checked((ushort)(text[0] + 55))).ToString(), 1);
			}
		}
		return fields.AddFieldAsXml(TaxonomyFeatureReceiver.BuildFieldSchema(((object)(SPFieldType)3).ToString(), displayName, text, string.Empty, string.Empty, string.Empty, textField.ToString("B"), string.Empty, showInViewForms: false, hidden: true, canToggleHidden: true, demoteValueIntoStream: false, bDefaultListField: false), false, (SPAddFieldOptions)12);
	}

	public override void OnAdded(SPAddFieldOptions op)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		((SPField)this).OnAdded(op);
		if (Fields == null || Fields.Web == null)
		{
			return;
		}
		try
		{
			if (Fields.Web.AvailableFields[((SPField)this).Id] is TaxonomyField taxonomyField)
			{
				if (((SPField)this).ParentList != null)
				{
					try
					{
						_ = ((SPField)this).ParentList.Fields[taxonomyField.textField];
					}
					catch (ArgumentException)
					{
						SPField val = Fields.Web.AvailableFields[taxonomyField.TextField];
						((SPField)this).ParentList.Fields.AddFieldAsXml(val.SchemaXml, false, (SPAddFieldOptions)12);
					}
				}
				else if (!IsKeyword)
				{
					if (textField == Guid.Empty)
					{
						AddHiddenTextField(Fields);
					}
					else
					{
						try
						{
							_ = Fields.Web.AvailableFields[taxonomyField.textField];
						}
						catch (ArgumentException)
						{
							AddHiddenTextField(Fields);
						}
					}
				}
			}
		}
		catch (ArgumentException)
		{
		}
		if (((SPField)this).ParentList != null)
		{
			ULS.SendTraceTag(846231864u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Adding hidden text field and event receivers to list");
			try
			{
				_ = ((SPField)this).ParentList.Fields[TextField];
			}
			catch (ArgumentException)
			{
				AddHiddenTextField(((SPField)this).ParentList.Fields);
			}
			try
			{
				_ = ((SPField)this).ParentList.Fields[new Guid("{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}")];
			}
			catch (ArgumentException)
			{
				try
				{
					SPField val2 = ((SPField)this).ParentList.ParentWeb.AvailableFields[new Guid("{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}")];
					((SPField)this).ParentList.Fields.AddFieldAsXml(val2.SchemaXml, false, (SPAddFieldOptions)12);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(943027048u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Taxonomy Catch All Field did not exist in the site columns");
				}
			}
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			string fullName = executingAssembly.FullName;
			AddEventReceiverIfNotExists(((SPField)this).ParentList.EventReceivers, (SPEventReceiverType)1, fullName, "Microsoft.SharePoint.Taxonomy.TaxonomyItemEventReceiver", "TaxonomyItemSynchronousAddedEventReceiver", (SPEventReceiverSynchronization)1);
			AddEventReceiverIfNotExists(((SPField)this).ParentList.EventReceivers, (SPEventReceiverType)2, fullName, "Microsoft.SharePoint.Taxonomy.TaxonomyItemEventReceiver", "TaxonomyItemUpdatingEventReceiver", (SPEventReceiverSynchronization)1);
			((SPField)this).ParentList.Update();
		}
		lock (NewFieldPropertyAccesor)
		{
			if (NewFieldPropertyAccesor.ContainsKey(ConnectionId) && NewFieldPropertyAccesor[ConnectionId].ContainsKey(((SPField)this).Title))
			{
				ULS.SendTraceTag(829978490u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Updating custom properties of TaxonomyField");
				UpdateFromDictionary(NewFieldPropertyAccesor[ConnectionId][((SPField)this).Title]);
				((SPField)this).Update();
				if (NewFieldPropertyAccesor[ConnectionId].Count == 1)
				{
					NewFieldPropertyAccesor.Remove(ConnectionId);
				}
				else
				{
					NewFieldPropertyAccesor[ConnectionId].Remove(((SPField)this).Title);
				}
			}
			else
			{
				ULS.SendTraceTag(829978672u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Saving hidden text field name");
				((SPField)this).Update();
			}
		}
	}

	internal static void AddEventReceiverIfNotExists(SPEventReceiverDefinitionCollection eventReceiverCollection, SPEventReceiverType type, string assembly, string className, string receiverName, SPEventReceiverSynchronization synchronization)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (eventReceiverCollection == null)
		{
			throw new ArgumentNullException("eventReceiverCollection");
		}
		if (string.IsNullOrEmpty(assembly))
		{
			throw new ArgumentNullException("Valid assembly name required");
		}
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)eventReceiverCollection)
		{
			SPEventReceiverDefinition val = item;
			if (val.Assembly == assembly && className == val.Class && type == val.Type && val.Synchronization == synchronization)
			{
				return;
			}
		}
		SPEventReceiverDefinition val2 = eventReceiverCollection.Add();
		val2.Name = receiverName;
		val2.Type = type;
		val2.Assembly = assembly;
		val2.Class = className;
		val2.Synchronization = synchronization;
		val2.Update();
	}

	public override void OnDeleting()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		((SPField)this).OnDeleting();
		if (((SPField)this).ParentList == null)
		{
			return;
		}
		try
		{
			SPField val = Fields[TextField];
			val.Hidden = false;
			val.Update();
			val.Delete();
		}
		catch (ArgumentException)
		{
		}
		bool flag = false;
		foreach (SPField item in (SPBaseCollection)Fields)
		{
			SPField val2 = item;
			if (val2 is TaxonomyField && val2.InternalName != ((SPField)this).InternalName)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Assembly executingAssembly = Assembly.GetExecutingAssembly();
			List<SPEventReceiverDefinition> list = new List<SPEventReceiverDefinition>();
			foreach (SPEventReceiverDefinition item2 in (SPBaseCollection)((SPField)this).ParentList.EventReceivers)
			{
				SPEventReceiverDefinition val3 = item2;
				if (val3.Assembly == executingAssembly.FullName && val3.Class == "Microsoft.SharePoint.Taxonomy.TaxonomyItemEventReceiver")
				{
					list.Add(val3);
				}
			}
			while (list.Count > 0)
			{
				list[0].Delete();
				list.RemoveAt(0);
			}
		}
		if (!IsKeyword)
		{
			return;
		}
		try
		{
			SPField fieldByInternalName = ((SPField)this).ParentList.Fields.GetFieldByInternalName("Keywords");
			if (fieldByInternalName != null && fieldByInternalName.CanToggleHidden)
			{
				fieldByInternalName.Hidden = false;
				fieldByInternalName.Update();
			}
		}
		catch (ArgumentException)
		{
		}
	}

	public override Dictionary<string, object> GetJsonClientFormFieldSchema(SPControlMode mode)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (fieldSchema == null)
		{
			fieldSchema = ((SPFieldLookup)this).GetJsonClientFormFieldSchema(mode);
			fieldSchema["SspId"] = SspId;
			fieldSchema["TermSetId"] = TermSetId;
			fieldSchema["AnchorId"] = AnchorId;
			fieldSchema["AllowFillIn"] = Open;
			fieldSchema["WidthCSS"] = "ms-long";
			fieldSchema["Lcid"] = CultureInfo.CurrentUICulture.LCID;
			fieldSchema["IsSpanTermSets"] = IsKeyword;
			fieldSchema["IsSpanTermStores"] = IsKeyword;
			fieldSchema["IsAddTerms"] = Open && (IsKeyword || CreateValuesInEditForm);
			fieldSchema["IsUseCommaAsDelimiter"] = true;
			fieldSchema["Disable"] = !IsTermSetValid || !IsAnchorValid;
			fieldSchema["WebServiceUrl"] = TaxonomyInternalService.GetWebServiceUrl(Web).AbsoluteUri;
			string text = ((SPField)this).GetCustomProperty("TextField") as string;
			if (!string.IsNullOrEmpty(text))
			{
				Guid result = default(Guid);
				if (Guid.TryParse(text, out result))
				{
					try
					{
						SPField val = ((SPField)this).ParentList.Fields[result];
						if (val != null)
						{
							fieldSchema["HiddenListInternalName"] = val.InternalName;
						}
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(18917257u, ULSCat.msoulscat_OSRV_Taxonomy, ex);
					}
				}
			}
		}
		return fieldSchema;
	}

	protected override bool HasValue(object value)
	{
		bool result = false;
		if (value != DBNull.Value && value != null)
		{
			if (((SPFieldLookup)this).AllowMultipleValues)
			{
				if (value is TaxonomyFieldValueCollection { Count: >0 })
				{
					result = true;
				}
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	internal int AddInvalidTermToHiddenList(TaxonomyFieldValue value)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		int returnValue = -1;
		if (value != null)
		{
			CommonValidator.ValidateName(value.Label, "value");
			Guid termSetId;
			Guid termStoreId;
			if (IsKeyword)
			{
				termSetId = Guid.Empty;
				termStoreId = Guid.Empty;
			}
			else
			{
				termSetId = TermSetId;
				termStoreId = SspId;
			}
			SPUtility.ValidateFormDigest();
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Expected O, but got Unknown
				//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a9: Expected O, but got Unknown
				//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
				//IL_02c6: Expected O, but got Unknown
				//IL_0367: Unknown result type (might be due to invalid IL or missing references)
				//IL_036d: Invalid comparison between Unknown and I4
				SPSite val = new SPSite(Fields.Web.Site.ID);
				try
				{
					SPList lookupList = GetLookupList(val);
					if (lookupList != null)
					{
						if (ContentIterator.UseLargeListQuerySemantics(lookupList))
						{
							SPQuery query = BuildQueryForTerm(new Guid(value.TermGuid), 0, useIndex: true);
							ContentIterator ci = new ContentIterator();
							ci.ProcessListItems(lookupList, query, delegate(SPListItem item)
							{
								Guid guid = new Guid(((SPItem)item)["IdForTermSet"].ToString());
								if (guid == termSetId)
								{
									object obj = ((SPItem)item)["Term"];
									string text = ((obj == null) ? string.Empty : obj.ToString());
									if (text.Equals(value.Label, StringComparison.OrdinalIgnoreCase))
									{
										returnValue = ((SPItem)item).ID;
										ci.Cancel = true;
									}
								}
							}, null);
						}
						else
						{
							SPQuery val2 = new SPQuery();
							StringBuilder stringBuilder = new StringBuilder("<View Scope=\"RecursiveAll\"><Query><Where>");
							stringBuilder.Append("<And><And><Eq><FieldRef Name=\"");
							stringBuilder.Append("IdForTerm");
							stringBuilder.Append("\"></FieldRef><Value Type=\"Text\">");
							stringBuilder.Append(value.TermGuid);
							stringBuilder.Append("</Value></Eq><Eq><FieldRef Name=\"");
							stringBuilder.Append("IdForTermSet");
							stringBuilder.Append("\"></FieldRef><Value Type=\"Text\">");
							stringBuilder.Append(termSetId);
							stringBuilder.Append("</Value></Eq></And><Eq><FieldRef Name=\"");
							stringBuilder.Append("Term");
							stringBuilder.Append("\"></FieldRef><Value Type=\"Text\">");
							stringBuilder.Append(value.Label);
							stringBuilder.Append("</Value></Eq></And></Where>");
							stringBuilder.Append(ContentIterator.ItemEnumerationOrderByID);
							stringBuilder.Append("</Query></View>");
							val2.ViewXml = stringBuilder.ToString();
							val2.RowLimit = 1u;
							SPListItemCollection items = lookupList.GetItems(val2);
							if (((SPBaseCollection)items).Count > 0)
							{
								returnValue = ((SPItem)items[0]).ID;
							}
						}
						if (returnValue < 0)
						{
							bool contentTypeSetInQueryString = false;
							bool flag = false;
							if (SPContext.Current != null)
							{
								contentTypeSetInQueryString = SPContext.Current.ContentTypeSetInQueryString;
								SPContext.Current.ContentTypeSetInQueryString = false;
								flag = true;
							}
							try
							{
								SPListItem val3 = lookupList.AddItem();
								((SPItem)val3)["IdForTerm"] = value.TermGuid;
								((SPItem)val3)["IdForTermSet"] = termSetId;
								((SPItem)val3)["IdForTermStore"] = termStoreId;
								((SPItem)val3)["CatchAllData"] = "UNVALIDATED";
								((SPItem)val3)["Term"] = value.Label;
								((SPItem)val3)["Path"] = value.Label;
								foreach (SPField item in (SPBaseCollection)lookupList.Fields)
								{
									SPField val4 = item;
									if (val4.Title.StartsWith("Term", StringComparison.Ordinal))
									{
										((SPItem)val3)[val4.Title] = value.Label;
									}
									else if (val4.Title.StartsWith("Path", StringComparison.Ordinal))
									{
										((SPItem)val3)[val4.Title] = value.Label;
									}
								}
								((SPItem)val3).Update();
								returnValue = ((SPItem)val3).ID;
								if ((int)val3.FileSystemObjectType == 1)
								{
									throw new InvalidOperationException();
								}
								returnValue = ((SPItem)val3).ID;
								return;
							}
							finally
							{
								if (flag)
								{
									SPContext.Current.ContentTypeSetInQueryString = contentTypeSetInQueryString;
								}
							}
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
			return returnValue;
		}
		throw new ArgumentException();
	}

	internal void UpdateFromDictionary(Dictionary<string, string> values)
	{
		if (values.ContainsKey("SspId"))
		{
			sspId = new Guid(values["SspId"]);
		}
		if (values.ContainsKey("TermSetId"))
		{
			termSetId = new Guid(values["TermSetId"]);
		}
		if (values.ContainsKey("AnchorId"))
		{
			anchorId = new Guid(values["AnchorId"]);
		}
		if (values.ContainsKey("UserCreated"))
		{
			userCreated = bool.Parse(values["UserCreated"]);
		}
		if (values.ContainsKey("Open"))
		{
			open = bool.Parse(values["Open"]);
		}
		if (values.ContainsKey("IsPathRendered"))
		{
			isPathRendered = bool.Parse(values["IsPathRendered"]);
		}
		if (values.ContainsKey("TargetTemplate"))
		{
			targetTemplate = values["TargetTemplate"];
		}
		if (values.ContainsKey("CreateValuesInEditForm"))
		{
			createValuesInEditForm = bool.Parse(values["CreateValuesInEditForm"]);
		}
		if (values.ContainsKey("IsKeyword"))
		{
			isKeyword = bool.Parse(values["IsKeyword"]);
		}
	}

	internal void SaveNewFieldProperty(string name, string value)
	{
		int connectionId = ConnectionId;
		Dictionary<string, Dictionary<string, string>> dictionary = null;
		lock (NewFieldPropertyAccesor)
		{
			if (!NewFieldPropertyAccesor.ContainsKey(connectionId))
			{
				NewFieldPropertyAccesor.Add(connectionId, new Dictionary<string, Dictionary<string, string>>());
			}
			dictionary = NewFieldPropertyAccesor[connectionId];
		}
		string title = ((SPField)this).Title;
		if (!(name == "SspId") && name == "TermSetId")
		{
			try
			{
				if (!ValidateTermSetId(new Guid(value)))
				{
					if (dictionary.ContainsKey(title))
					{
						dictionary[title].Clear();
					}
					ULS.SendTraceTag(829978674u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Tried to save an invalid term set id: {0}", value);
					throw new ArgumentOutOfRangeException();
				}
			}
			catch (FormatException innerException)
			{
				if (dictionary.ContainsKey(title))
				{
					dictionary[title].Clear();
				}
				ULS.SendTraceTag(829978675u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Tried to save an invalid term set id");
				throw new FormatException(Resources.GetString("ValueNotAGuid"), innerException);
			}
		}
		if (!dictionary.ContainsKey(title))
		{
			dictionary.Add(title, new Dictionary<string, string>());
		}
		if (dictionary[title].ContainsKey(name))
		{
			dictionary[title][name] = value;
		}
		else
		{
			dictionary[title].Add(name, value);
		}
	}

	private void Initialize(SPFieldCollection fields)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		CodeToRunElevated val = null;
		fieldsCollection = fields;
		SetProperties();
		if (((SPFieldLookup)this).LookupList != null)
		{
			return;
		}
		if (fields == null)
		{
			ULS.SendTraceTag(829978676u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Field collection was null when creating a taxonomy field");
			throw new ArgumentNullException(Resources.GetString("FieldsObjectNull"));
		}
		if (fields.Web == null || fields.Web.Site == null || fields.Web.Site.RootWeb == null)
		{
			ULS.SendTraceTag(829978677u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Root web of fields collection could not be retrieved");
			throw new ArgumentNullException(Resources.GetString("FieldsObjectNull"));
		}
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Expected O, but got Unknown
				SPSite val2 = new SPSite(fields.Web.Site.ID);
				try
				{
					((SPFieldLookup)this).LookupList = GetLookupListId(val2).ToString("B");
					((SPFieldLookup)this).LookupWebId = val2.RootWeb.ID;
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			};
		}
		SPSecurity.RunWithElevatedPrivileges(val);
		((SPFieldLookup)this).LookupField = "Term$Resources:core,Language;";
	}

	internal static int GetEffectiveLcid(int lcid, TermStore termStore)
	{
		int result = lcid;
		if (lcid == -1 && termStore != null)
		{
			result = termStore.DefaultLanguage;
		}
		else if (lcid == -2 && termStore != null)
		{
			result = termStore.WorkingLanguage;
		}
		else if (!termStore.Languages.Contains(lcid))
		{
			result = termStore.DefaultLanguage;
		}
		return result;
	}

	private bool ValidateTermSetId(Guid id)
	{
		TermSet termSet = null;
		try
		{
			TaxonomySession taxonomySession;
			if (!SPKillSwitch.IsActivated(KillSwitches_CsrFieldSchemaPerf, "5/19/2016", "WEX_TaxonomyFieldCsrFieldSchemaPerf_OM2907592"))
			{
				if (IsKeyword)
				{
					return KeywordsTermStore != null;
				}
				taxonomySession = TaxonomySession;
			}
			else
			{
				taxonomySession = new TaxonomySession(Site);
				if (IsKeyword)
				{
					if (taxonomySession.TermStores.Count > 0)
					{
						return true;
					}
					return false;
				}
			}
			TermStore termStore = taxonomySession.TermStores[SspId];
			if (termStore != null)
			{
				termSet = termStore.GetTermSet(id);
				if (termSet != null && !termSet.IsAvailableForTagging)
				{
					termSet = null;
				}
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			ULS.SendTraceTag(1647801717u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Term store not found while validating termset Id");
		}
		return termSet != null;
	}

	private string ValidMultiTaxonomyFieldValue(TaxonomyFieldValueCollection taxFieldCollection)
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (TaxonomyFieldValue item in taxFieldCollection)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(SPFieldMultiChoiceValue.Delimiter);
			}
			stringBuilder.Append(ValidTaxonomyFieldValue(item));
		}
		return stringBuilder.ToString();
	}

	internal string ValidTaxonomyFieldValue(TaxonomyFieldValue taxFieldValue)
	{
		taxFieldValue = ValidateTaxonomyFieldValue(taxFieldValue);
		if (taxFieldValue != null)
		{
			return taxFieldValue.WssId.ToString(CultureInfo.InvariantCulture) + SPFieldMultiColumnValue.Delimiter + taxFieldValue.ToString();
		}
		return string.Empty;
	}

	private static Guid ParseGuidFromCustomProperty(object obj)
	{
		try
		{
			if (obj == null)
			{
				return Guid.Empty;
			}
			if (!(obj is Guid result))
			{
				return new Guid((string)obj);
			}
			return result;
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(18658124u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "ParseGuidFromCustomProperty: Guid format is invalid.");
			return Guid.Empty;
		}
	}

	private void SetProperties()
	{
		object customProperty = ((SPField)this).GetCustomProperty("SspId");
		if (customProperty != null)
		{
			SspId = ParseGuidFromCustomProperty(customProperty);
		}
		customProperty = ((SPField)this).GetCustomProperty("TermSetId");
		if (customProperty != null)
		{
			Guid guid = ParseGuidFromCustomProperty(customProperty);
			if (guid != Guid.Empty)
			{
				try
				{
					TermSetId = guid;
				}
				catch (ArgumentOutOfRangeException)
				{
					ULS.SendTraceTag(829978722u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Could not create the taxonomy field.  Field name is {0}, URL is {1}", ((SPField)this).Title, (fieldsCollection.List != null) ? fieldsCollection.List.DefaultViewPath.DecodedUrl : "unknown list");
				}
			}
		}
		customProperty = ((SPField)this).GetCustomProperty("IsKeyword");
		if (customProperty != null)
		{
			IsKeyword = (bool)customProperty;
		}
		customProperty = ((SPField)this).GetCustomProperty("AnchorId");
		if (customProperty != null)
		{
			AnchorId = ParseGuidFromCustomProperty(customProperty);
		}
		customProperty = ((SPField)this).GetCustomProperty("UserCreated");
		if (customProperty != null)
		{
			UserCreated = (bool)customProperty;
		}
		customProperty = ((SPField)this).GetCustomProperty("Open");
		if (customProperty != null)
		{
			Open = (bool)customProperty;
		}
		customProperty = ((SPField)this).GetCustomProperty("TextField");
		if (customProperty != null)
		{
			try
			{
				TextField = new Guid((string)customProperty);
			}
			catch (FormatException)
			{
				if (((SPField)this).Id == HashTagsFieldGuid)
				{
					textField = HashTagsHTFieldId;
				}
				else
				{
					textField = Guid.Empty;
				}
			}
		}
		customProperty = ((SPField)this).GetCustomProperty("IsPathRendered");
		if (customProperty != null)
		{
			IsPathRendered = (bool)customProperty;
		}
		customProperty = ((SPField)this).GetCustomProperty("TargetTemplate");
		if (customProperty != null)
		{
			TargetTemplate = (string)customProperty;
		}
		customProperty = ((SPField)this).GetCustomProperty("CreateValuesInEditForm");
		if (customProperty != null)
		{
			CreateValuesInEditForm = (bool)customProperty;
		}
		else
		{
			CreateValuesInEditForm = false;
		}
	}

	public static int[] GetWssIdsOfKeywordTerm(SPSite site, Guid termId, int limit)
	{
		return GetWssIdsOfTerm(site, Guid.Empty, Guid.Empty, termId, includeDescendants: false, limit);
	}

	public static int[] GetWssIdsOfTerm(SPSite site, Guid termStoreId, Guid termSetId, Guid termId, bool includeDescendants, int limit)
	{
		if (termSetId == Guid.Empty && includeDescendants)
		{
			throw new ArgumentException("Cannont include descendants on keyword searches");
		}
		List<int> children = new List<int>();
		if (limit > 0 && site != null)
		{
			TaxonomySession taxonomySession = new TaxonomySession(site);
			TermStore termStore = null;
			if (termSetId == Guid.Empty)
			{
				Term term = taxonomySession.GetTerm(termId);
				if (term != null)
				{
					termStore = term.TermStore;
				}
			}
			else
			{
				try
				{
					termStore = taxonomySession.TermStores[termStoreId];
				}
				catch (ArgumentException)
				{
				}
			}
			if (termStore != null)
			{
				List<int> itemIds;
				if (includeDescendants)
				{
					if (!termStore.Cache.WssIdCache.TryGetTermAndChildrenWssIds(site.ID, termSetId, termId, limit, out children))
					{
						termStore.Cache.WssIdCache.LoadChildren(site, termStore, termSetId, elevateIfNecessary: true);
						if (!termStore.Cache.WssIdCache.TryGetTermAndChildrenWssIds(site.ID, termSetId, termId, limit, out children))
						{
							ULS.SendTraceTag(1647801718u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "The cache did not load properly and children could not be found");
						}
					}
				}
				else if (TryGetWssIdsOfTerm(site, termStore, termSetId, termId, limit, out itemIds))
				{
					if (itemIds.Count > limit)
					{
						children.AddRange(itemIds);
						children.RemoveRange(limit, checked(children.Count - limit));
					}
					else
					{
						children = itemIds;
					}
				}
			}
		}
		return children.ToArray();
	}

	public static string FilteringJavascript()
	{
		if (SPContext.Current.Site.CompatibilityLevel > 14)
		{
			return "var listId;\r\n            var fieldId;\r\n            var currentFilteredId;\r\n            var webServiceUrl;\r\n            var currentFilterMenu;\r\n            var isIncludeDescendants;\r\n\r\n            function RemoveGroupStringAndIsGroupRender(strUrl)\r\n            {\r\n                var groupString = /GroupString=[^&]*/gi;\r\n                strUrl = strUrl.replace(groupString, '');\r\n                var groupRender = /&IsGroupRender=TRUE/gi;\r\n                strUrl = strUrl.replace(groupRender, '');\r\n                return strUrl;\r\n            }\r\n\r\n            function GetFilterString(view, fieldName, key, termId, localIncludeDescendants)\r\n            {\r\n                var strUrl = window.parent.DeferCall('GetSource2', null, window.parent.ctxFilter != null ? window.parent.ctxFilter.clvp : null, true);\r\n                if (strUrl == null)\r\n                    strUrl = window.parent.window.location.href;\r\n                var strDocUrl = CanonicalizeUrlEncodingCase(strUrl);\r\n                var uri = new URI(strDocUrl, {disableEncodingDecodingForLegacyCode: true});\r\n                strDocUrl = '?' + uri.getQuery();\r\n\r\n                // Remove GroupString and IsGroupRender arguments\r\n                // These two arguments are not meant to be query string values for the filter dropdown\r\n                strDocUrl = RemoveGroupStringAndIsGroupRender(strDocUrl);\r\n\r\n                // remove the paged part if any\r\n                strDocUrl = RemoveOnlyPagingArgs(strDocUrl);\r\n\r\n                viewGuid=window.parent.GetUrlKeyValue('View', true);\r\n                if (viewGuid=='')\r\n                {\r\n                    strDocUrl=window.parent.StURLSetVar2(strDocUrl, 'View', view);\r\n                    viewGuid=view;\r\n                }\r\n                if (view.toLowerCase() !=viewGuid.toLowerCase())\r\n                {\r\n                    var encodedView=escapeProperly(view);\r\n                    if (encodedView.toLowerCase() !=viewGuid.toLowerCase())\r\n                    {\r\n                        var pattern=/\\?[^?]*/i;\r\n                        var idxQuery=strDocUrl.indexOf('?');\r\n                        if (idxQuery !=-1)\r\n                            strDocUrl=strDocUrl.replace(pattern,'?View='+view);\r\n                        else\r\n                            strDocUrl=strDocUrl+'?View='+view;\r\n                    }\r\n                }\r\n                var arrayField=strDocUrl.match('FilterFields?([0-9]+)='+fieldName+'&');\r\n                if (!arrayField)\r\n                {\r\n                    var idxQuery=strDocUrl.indexOf('?');\r\n                    if (idxQuery !=-1)\r\n                        strDocUrl=strDocUrl+'&';\r\n                    else\r\n                        strDocUrl=strDocUrl+'?';\r\n                    i=0;\r\n                    do\r\n                    {\r\n                        i++;\r\n                        FilterArray=strDocUrl.match('FilterFields?'+i+'=[^&]*');\r\n                    } while (FilterArray);\r\n                    var filterDataRegEx = new RegExp('FilterData'+i+'=[^&]*[&]*','g');\r\n                    strDocUrl = strDocUrl.replace(filterDataRegEx,'');\r\n                    if (!localIncludeDescendants)\r\n                    {\r\n                        strDocUrl=strDocUrl+'FilterField'+i+'='+fieldName+'&FilterValue'+i+'='+escapeProperly(key)+'&FilterOp'+i+'=In&FilterLookupId'+i+'=1&FilterData'+i+'=0%2C'+escapeProperly(termId);\r\n                    }\r\n                    else\r\n                    {\r\n                        strDocUrl=strDocUrl+'FilterField'+i+'='+fieldName+'&FilterValue'+i+'='+escapeProperly(key)+'&FilterOp'+i+'=In&FilterLookupId'+i+'=1&FilterData'+i+'=1%2C'+escapeProperly(termId);\r\n                    }\r\n                    strDocUrl=strDocUrl.replace('Filter=1&', '');\r\n                }\r\n                else\r\n                {\r\n                    filterNo=parseInt(arrayField[1]);\r\n                    var arrayValue=strDocUrl.match('FilterValue'+filterNo+'=[^&]*');\r\n                    if (arrayValue)\r\n                    {\r\n                        if (!localIncludeDescendants)\r\n                            strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterValue'+filterNo+'='+escapeProperly(key));\r\n                        else\r\n                            strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterValue'+filterNo+'='+escapeProperly(key));\r\n                    }\r\n                    else\r\n                    {\r\n                        if (!localIncludeDescendants)\r\n                            strDocUrl = strDocUrl + '&FilterValue'+filterNo+'='+escapeProperly(key);\r\n                        else\r\n                            strDocUrl = strDocUrl + '&FilterValue'+filterNo+'='+escapeProperly(key);\r\n                    }\r\n\r\n                    var arrayValue=strDocUrl.match('FilterOp'+filterNo+'=[^&]*');\r\n                    if (arrayValue)\r\n                    {\r\n                        strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterOp'+filterNo+'=In');\r\n                    }\r\n                    else\r\n                    {\r\n                        strDocUrl = strDocUrl + '&FilterOp'+filterNo+'=In';\r\n                    }\r\n\r\n                    var arrayValue=strDocUrl.match('FilterLookupId'+filterNo+'=[^&]*');\r\n                    if (arrayValue)\r\n                    {\r\n                        strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterLookupId'+filterNo+'=1');\r\n                    }\r\n                    else\r\n                    {\r\n                        strDocUrl = strDocUrl + '&FilterLookupId'+filterNo+'=1';\r\n                    }\r\n\r\n                    var arrayValue=strDocUrl.match('FilterData'+filterNo+'=[^&#]*');\r\n                    if (arrayValue)\r\n                    {\r\n                        if (!localIncludeDescendants)\r\n                            strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterData'+filterNo+'=0%2C'+escapeProperly(termId));\r\n                        else\r\n                            strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterData'+filterNo+'=1%2C'+escapeProperly(termId));\r\n                    }\r\n                    else\r\n                    {\r\n                        if (!localIncludeDescendants)\r\n                            strDocUrl = strDocUrl + 'FilterData'+filterNo+'=0%2C'+escapeProperly(termId);\r\n                        else\r\n                            strDocUrl = strDocUrl + 'FilterData'+filterNo+'=1%2C'+escapeProperly(termId);\r\n                    }\r\n\r\n                    strDocUrl=strDocUrl.replace('Filter=1&', '');\r\n                }\r\n                arrayField=strDocUrl.match('FilterField([0-9]+)=');\r\n                if (!arrayField)\r\n                    strDocUrl=strDocUrl+'&FilterClear=1';\r\n                else\r\n                    strDocUrl=strDocUrl.replace('&FilterClear=1', '');\r\n\r\n                uri.setQuery(strDocUrl);\r\n                strDocUrl = uri.getString();\r\n\r\n                var ich = strDocUrl.indexOf('?');\r\n                ich = strDocUrl.substr(ich + 1).indexOf('?');\r\n                if (ich >= 0)\r\n                    debugger;\r\n                return strDocUrl;\r\n            }\r\n\r\n            function SelectAndEngage(index)\r\n            {\r\n                for (i = 0 ; i < index ; i++)\r\n                {\r\n                    window.parent.MoveMenuSelection(currentFilterMenu, 1);\r\n                }\r\n                window.parent.EngageSelection(currentFilterMenu, false, false, true);\r\n            }\r\n\r\n            function ToggleVisibility(id)\r\n            {\r\n                // First find the node that was clicked\r\n                // then on the children (there deeper then parent, ie string is longer)\r\n                // open if it's parent is open\r\n                var found = false;\r\n                var opening;\r\n                var baseLength;\r\n                var currLength;\r\n                var currChange = true;\r\n                var currentHierarchy;\r\n                var currentLength;\r\n                for (var i=0;i<currentFilterMenu.childNodes.length;i++)\r\n                {\r\n                    if (found)\r\n                    {\r\n                        currentHierarchy = currentFilterMenu.childNodes[i].getAttribute('hierarchy');\r\n                        if (opening)\r\n                        {\r\n                            currentLength = currentHierarchy.length;\r\n                            if (currentLength > baseLength)\r\n                            {\r\n                                if (currChange)\r\n                                {\r\n                                    // Make it visible\r\n                                    currentFilterMenu.childNodes[i].style.display = '';\r\n                                    // if plus, set currChange false, set currLength to length\r\n                                    if (currentHierarchy.indexOf('+') != -1)\r\n                                    {\r\n                                        currChange = false;\r\n                                        currLength = currentLength;\r\n                                    }\r\n                                    // else continue\r\n                                }\r\n                                else if (currentLength <= currLength)\r\n                                {\r\n                                    // Make it visible\r\n                                    currentFilterMenu.childNodes[i].style.display = '';\r\n                                    // if plus, set currChange false, set currLength to length\r\n                                    if (currentHierarchy.indexOf('+') != -1)\r\n                                    {\r\n                                        currChange= false;\r\n                                        currLength = currentLength;\r\n                                    }\r\n                                    // else set currChange to true\r\n                                    else\r\n                                    {\r\n                                        currChange = true;\r\n                                    }\r\n                                }\r\n                            }\r\n                            else\r\n                            {\r\n                                // Stop processing by setting found to false\r\n                                found = false;\r\n                            }\r\n                        }\r\n                        else\r\n                        {\r\n                            if (currentHierarchy.length > baseLength)\r\n                            {\r\n                                currentFilterMenu.childNodes[i].style.display = 'none';\r\n                            }\r\n                            else\r\n                            {\r\n                                found = false;\r\n                            }\r\n                        }\r\n                    }\r\n                    if (!found && currentFilterMenu.childNodes[i].id == id)\r\n                    {\r\n                        found = true;\r\n                        var spaces = currentFilterMenu.childNodes[i].getAttribute('spaces');\r\n                        var hierarchy = currentFilterMenu.childNodes[i].getAttribute('hierarchy');\r\n                        if (hierarchy.indexOf('+') != -1)\r\n                        {\r\n                            currentFilterMenu.childNodes[i].setAttribute('hierarchy', spaces + '- ');\r\n                            opening = true;\r\n                        }\r\n                        else\r\n                        {\r\n                            currentFilterMenu.childNodes[i].setAttribute('hierarchy', spaces + '+ ');\r\n                            opening = false;\r\n                        }\r\n                        baseLength = hierarchy.length;\r\n                    }\r\n                }\r\n                currentFilterMenu._onDestroy=null;\r\n                window.parent.OMenu(currentFilterMenu, window.parent.filterTable, true, null, -1);\r\n                currentFilterMenu._onDestroy=window.parent.OnMouseOutFilter;\r\n            }\r\n\r\n            function SetCallbackFunctions()\r\n            {\r\n                if (!(window.parent.onSuccessCallbackFunction))\r\n                {\r\n                    ExecuteScriptText(GetCallbackFunctionStrings());\r\n                }\r\n\r\n                if (!(window.parent.onSuccessCallbackFunction))\r\n                {\r\n                    alert('Script did not load in parent window');\r\n                }\r\n            }\r\n\r\n            function GetCallbackFunctionStrings()\r\n            {\r\n                return 'function onSuccessCallbackFunction(result, userContext)' +\r\n                   '{' +\r\n                        \"var level = userContext['level'];\" +\r\n                        \"var view = userContext['view'];\" +\r\n                        \"var id = userContext['id'];\" +\r\n                        \"var filterField = userContext['fieldName'];\" +\r\n                        \"var frameIndex = userContext['frameIndex'];\" +\r\n                        \"var paging = userContext['paging'];\" +\r\n                        \"var filterMenu = userContext['currentFilterMenu'];\" +\r\n                        'if (filterMenu != null)' +\r\n                        '{' +\r\n                            \"if (filterTable != null && filterTable.getAttribute('Name') != null)\" +\r\n                            '{' +\r\n                            \"    var iframe=document.getElementById('FilterIframe'+filterTable.getAttribute('CtxNum')); \" +\r\n                            '    if (iframe != null)' +\r\n                            '    {' +\r\n                            '        var iframeDoc=null;' +\r\n                            '        if (iframe.contentDocument)' +\r\n                            '        {' +\r\n                            '            iframeDoc=iframe.contentDocument;' +\r\n                            '        }' +\r\n                            '        else if (iframe.contentWindow && iframe.contentWindow.document)' +\r\n                            '        {' +\r\n                            '            iframeDoc=iframe.contentWindow.document;' +\r\n                            '        }' +\r\n                            '        else if (iframe.document)' +\r\n                            '        {' +\r\n                            '            iframeDoc=iframe.document;' +\r\n                            '        }' +\r\n                            '        var localPop;' +\r\n                            '        if (iframeDoc && iframeDoc.parentWindow && iframeDoc.parentWindow.PopulateFilterMenu)' +\r\n                                     '{' +\r\n                                        'localPop = iframeDoc.parentWindow.PopulateFilterMenu;' +\r\n                                     '}' +\r\n                                     'else if (iframeDoc && iframeDoc.defaultView && iframeDoc.defaultView.PopulateFilterMenu)' +\r\n                                     '{' +\r\n                                        'localPop = iframeDoc.defaultView.PopulateFilterMenu;' +\r\n                                     '}' +\r\n                            '        if (localPop)' +\r\n                            '        {' +\r\n                            \"          var receivedData = iframeDoc.createElement('SPAN'); \" +\r\n                            '           receivedData.innerHTML = result; ' +\r\n                            '           iframeDoc.body.appendChild(receivedData);' +\r\n                            '            receivedData = iframeDoc.body.lastChild.firstChild;' +\r\n                                        \"localPop(filterField, filterMenu, receivedData, frameIndex, view, level, '', paging == 'true'?'page' + id:id); \" +\r\n                                        'var menus;' +\r\n                                        \"if (paging == 'false')\" +\r\n                                        '{' +\r\n                                            'menus = document.getElementsByName(id);' +\r\n                                        '}' +\r\n                                        'else' +\r\n                                        '{' +\r\n                                            \"menus = document.getElementsByName('page' + id);\" +\r\n                                        '}' +\r\n                                        'if (menus != null)' +\r\n                                        '{' +\r\n                                            'for (var i = menus.length - 1; i >= 0 ; i--)' +\r\n                                            '{' +\r\n                                                'var menu = menus[i];' +\r\n                                                'if (menu != null)' +\r\n                                                '{' +\r\n                                                    \"if (paging == 'false')\" +\r\n                                                    '{' +\r\n                                                        \"   var spaces = menu.getAttribute('spaces');\" +\r\n                                                        \"   menu.removeAttribute('hierarchy');\" +\r\n                                                        \"   menu.setAttribute('hierarchy', spaces + '- ');\" +\r\n                                                    '}' +\r\n                                                    'else' +\r\n                                                    '{' +\r\n                                                        'menu.parentNode.removeChild(menu);' +\r\n                                                    '}' +\r\n                                                '}' +\r\n                                            '}' +\r\n                                        '}' +\r\n\"else alert('No values with: ' + id);\" +\r\n                            '           filterMenu._onDestroy= null;' +\r\n                            '           OMenu(filterMenu, filterTable, true, null, -1);' +\r\n                            '           filterMenu._onDestroy=OnMouseOutFilter;' +\r\n                           '        }' +\r\n\"else alert('no populate filter menu');\" +\r\n                            '    }' +\r\n\"else alert('no IFrame');\" +\r\n                            '}' +\r\n\"else alert('no filter table');\" +\r\n                        '}' +\r\n\"else alert('no filter menu');\" +\r\n                      '}' +\r\n                       'function onFailedCallbackFunction(result){alert(result);}';\r\n            }\r\n\r\n            function ExecuteScriptText(script)\r\n            {\r\n                    var elem = parent.window.document.createElement('SCRIPT');\r\n                    elem.setAttribute('type', 'text/javascript');\r\n                    if (parent.window.browseris.safari)\r\n                    {\r\n                        elem.innerHTML = script;\r\n                    }\r\n                    else\r\n                    {\r\n                        elem.text = script;\r\n                    }\r\n                    window.parent.document.body.appendChild(elem);\r\n            }\r\n\r\n            function PagingPopulateFilterMenu(filterField, id, level, frameIndex, view)\r\n            {\r\n                SetCallbackFunctions();\r\n\r\n                var context = {};\r\n                context['level'] = level;\r\n                context['view'] = view;\r\n                context['id'] = id;\r\n                context['fieldName'] = filterField;\r\n                context['frameIndex'] = frameIndex;\r\n                context['paging'] = 'true';\r\n                context['currentFilterMenu'] = currentFilterMenu;\r\n\r\n                var parameters = {};\r\n                parameters['listId'] = listId;\r\n                parameters['fieldId'] = fieldId;\r\n                parameters['termId'] = id;\r\n                parameters['currentFilteredId'] = currentFilteredId;\r\n                parameters['isIncludeDescendants'] = isIncludeDescendants;\r\n                window.parent.Sys.Net.WebServiceProxy.invoke(webServiceUrl, 'GetRestOfFilteringHierarchy', false, parameters, window.parent.Function.createDelegate(context, window.parent.onSuccessCallbackFunction), window.parent.Function.createDelegate(context, window.parent.onFailedCallbackFunction), context);\r\n            }\r\n\r\n            function DelayedPopulateFilterMenu(filterField, id, level, frameIndex, view)\r\n            {\r\n                var menus=window.parent.document.getElementsByName(id);\r\n                if (menus != null)\r\n                {\r\n                    for (var i = 0 ; i < menus.length; i++)\r\n                    {\r\n                        var menu = menus[i];\r\n                        if (menu != null)\r\n                        {\r\n                            menu.removeAttribute('onExpand');\r\n                            if (window.parent.document.parentWindow)\r\n                            {\r\n                                menu.setAttribute('onExpand', \"javascript:window.frames['\" + frameIndex + \"'].document.parentWindow.ToggleVisibility('\" + id + \"')\");\r\n                            }\r\n                            else\r\n                            {\r\n                                menu.setAttribute('onExpand', \"javascript:window.frames['\" + frameIndex + \"'].document.defaultView.ToggleVisibility('\" + id + \"')\");\r\n                            }\r\n                        }\r\n                    }\r\n                    SetCallbackFunctions();\r\n\r\n                    var context = {};\r\n                    context['level'] = level;\r\n                    context['view'] = view;\r\n                    context['id'] = id;\r\n                    context['fieldName'] = filterField;\r\n                    context['frameIndex'] = frameIndex;\r\n                    context['paging'] = 'false';\r\n                    context['currentFilterMenu'] = currentFilterMenu;\r\n\r\n                    var parameters = {};\r\n                    parameters['listId'] = listId;\r\n                    parameters['fieldId'] = fieldId;\r\n                    parameters['termId'] = id;\r\n                    parameters['currentFilteredId'] = currentFilteredId;\r\n                    parameters['isIncludeDescendants'] = isIncludeDescendants;\r\n                    window.parent.Sys.Net.WebServiceProxy.invoke(webServiceUrl, 'GetNextFilteringHierarchy', false, parameters, window.parent.Function.createDelegate(context, window.parent.onSuccessCallbackFunction), window.parent.Function.createDelegate(context, window.parent.onFailedCallbackFunction), context);\r\n\r\n                }\r\n                else\r\n                {\r\n                    alert('menu == null');\r\n                }\r\n            }\r\n\r\n            function InsertAfter(parentMenu, mi, insertAfter, previousTermsAdded)\r\n            {\r\n                if (insertAfter != null)\r\n                {\r\n                    var found = false;\r\n                    for (var i=0;i<parentMenu.childNodes.length;i++)\r\n                    {\r\n                        var id=parentMenu.childNodes[i].id;\r\n                        if (id == insertAfter && parentMenu.childNodes.length > (i + 1 + previousTermsAdded))\r\n                        {\r\n                            parentMenu.childNodes[i+1].parentNode.insertBefore(mi, parentMenu.childNodes[i+1+previousTermsAdded]);\r\n                            found = true;\r\n                            break;\r\n                        }\r\n                    }\r\n                    if (!found)\r\n                    {\r\n                        window.parent.AChld(parentMenu,mi);\r\n                    }\r\n                }\r\n                else\r\n                {\r\n                    window.parent.AChld(parentMenu, mi);\r\n                }\r\n            }\r\n\r\n            function PopulateFilterMenu(filterField, parentMenu, parentList, frameIndex, view, level, firstKey, insertAfter)\r\n            {\r\n                    var returnVal = '';\r\n\r\n                    var nodesInserted = 0;\r\n                    var currNode = parentList.firstChild;\r\n                    var newLevel = Number(level) + 1;\r\n                    while (currNode != null)\r\n                    {\r\n                        var key = currNode.innerHTML;\r\n                        if (key == '')\r\n                        {\r\n                            key = '0';\r\n                        }\r\n                        currNode = currNode.nextSibling;\r\n                        if (currNode != null)\r\n                        {\r\n                            var strMenuText = currNode.innerHTML;\r\n                            currNode = currNode.nextSibling;\r\n                            if (currNode != null)\r\n                            {\r\n                                var hasChildren = currNode.innerHTML;\r\n                                currNode = currNode.nextSibling;\r\n                                if (currNode != null)\r\n                                {\r\n                                    var highLight = currNode.innerHTML;\r\n                                    currNode = currNode.nextSibling;\r\n                                    if (currNode != null)\r\n                                    {\r\n                                        var termId = currNode.innerHTML;\r\n                                        currNode = currNode.nextSibling;\r\n\r\n                                        if (hasChildren)\r\n                                        {\r\n                                            var strFilterUrl=\"javascript:window.parent.HandleFilter(window.parent.event, '\"+ STSScriptEncode(GetFilterString(view, filterField, key, termId, isIncludeDescendants))+\"')\";\r\n                                            var mi = window.parent.CMOpt(strMenuText, strFilterUrl);\r\n                                            mi.id = termId;\r\n                                            mi.name = termId;\r\n                                            var spaces = '';\r\n                                            var j = 0;\r\n                                            for (j=1 ; j < level ; j++)\r\n                                            {\r\n                                                spaces = spaces + '&nbsp;';\r\n                                            }\r\n                                            mi.setAttribute('spaces', spaces);\r\n\r\n                                            var command;\r\n\r\n                                            if (window.parent.document.parentWindow)\r\n                                            {\r\n                                                command = \"javascript:window.frames['\" + frameIndex + \"'].document.parentWindow.DelayedPopulateFilterMenu('\" + filterField + \"','\" + termId + \"','\" + newLevel + \"','\" + frameIndex + \"','\" + view + \"', \" + isIncludeDescendants + \")\";\r\n                                            }\r\n                                            else\r\n                                            {\r\n                                                command = \"javascript:window.frames['\" + frameIndex + \"'].document.defaultView.DelayedPopulateFilterMenu('\" + filterField + \"','\" + termId + \"','\" + newLevel + \"','\" + frameIndex + \"','\" + view + \"', \" + isIncludeDescendants + \")\";\r\n                                            }\r\n                                            mi.setAttribute('name',termId);\r\n                                            mi.setAttribute('onExpand', command);\r\n                                            mi.setAttribute('hierarchy', spaces + '+ ');\r\n                                            InsertAfter(parentMenu, mi, insertAfter, nodesInserted++);\r\n                                        }\r\n                                        else\r\n                                        {\r\n                                            var strFilterUrl=\"javascript:window.parent.HandleFilter(window.parent.event, '\"+\tSTSScriptEncode(GetFilterString(view, filterField, key, termId, isIncludeDescendants))+\"')\";\r\n                                            var spaces = ' ';\r\n                                            var j = 0;\r\n                                            for (j=0 ; j < level ; j++)\r\n                                            {\r\n                                                spaces = spaces + '&nbsp;';\r\n                                            }\r\n                                            var mi=window.parent.CMOpt(strMenuText, strFilterUrl);\r\n                                            mi.setAttribute('spaces', spaces);\r\n                                            mi.setAttribute('hierarchy', spaces);\r\n                                            InsertAfter(parentMenu, mi, insertAfter, nodesInserted++);\r\n                                        }\r\n\r\n                                        if (highLight)\r\n                                        {\r\n                                            mi.setAttribute('checked', 'true');\r\n                                        }\r\n                                    }\r\n                                }\r\n                            }\r\n                        }\r\n                    }\r\n                    var paged = parentList.getAttribute('paging');\r\n                    var lastTermId = parentList.getAttribute('lastTermId');\r\n                    if (paged == 'true')\r\n                    {\r\n                        var mi = window.parent.CMOpt('', '');\r\n                        mi.id = 'page' + lastTermId;\r\n                        mi.name = 'page' + lastTermId;\r\n                        var spaces = '';\r\n                        var j = 0;\r\n                        for (j=1 ; j < level ; j++)\r\n                        {\r\n                            spaces = spaces + '&nbsp;';\r\n                        }\r\n                        if (window.parent.document.parentWindow)\r\n                        {\r\n                            command = \"javascript:window.frames['\" + frameIndex + \"'].document.parentWindow.PagingPopulateFilterMenu('\" + filterField + \"','\" + lastTermId + \"','\" + level + \"','\" + frameIndex + \"','\" + view + \"', \" + !isIncludeDescendants + \")\";\r\n                        }\r\n                        else\r\n                        {\r\n                            command = \"javascript:window.frames['\" + frameIndex + \"'].document.defaultView.PagingPopulateFilterMenu('\" + filterField + \"','\" + lastTermId + \"','\" + level + \"','\" + frameIndex + \"','\" + view + \"', \" + !isIncludeDescendants + \")\";\r\n                        }\r\n                        mi.setAttribute('name','page' + lastTermId);\r\n                        mi.setAttribute('onExpand', command);\r\n                        mi.setAttribute('spaces', spaces);\r\n                        mi.setAttribute('hierarchy', spaces + 'More');\r\n                        InsertAfter(parentMenu, mi, insertAfter, nodesInserted++);\r\n                    }\r\n\r\n                    return returnVal;\r\n            }\r\n\r\n            var includeMenu;\r\n\r\n            function InsertDescendantMenu(parentMenu, fieldName, view, descendantsKey)\r\n            {\r\n                var enabled = false;\r\n                isIncludeDescendants = false;\r\n                var text = '" + SPEncode.ScriptEncode(Resources.GetString("FilterMenueIncludeDescendants")) + "';\r\n                currentFilterMenu = window.parent.currentFilterMenu;\r\n\r\n                var strUrl = window.parent.DeferCall('GetSource2', null, window.parent.ctxFilter != null ? window.parent.ctxFilter.clvp : null, true);\r\n                if (strUrl == null)\r\n                    strUrl = window.parent.window.location.href;\r\n                var url = strUrl;\r\n                var arrayField = url.match('FilterField([0-9]+)='+fieldName);\r\n                if (arrayField !=null)\r\n                {\r\n                    var index = arrayField[1];\r\n                    enabled = true;\r\n                    arrayField = url.match('FilterData'+index+'=([^&#]*)');\r\n                    if (arrayField)\r\n                    {\r\n                        filterData = unescapeProperly(arrayField[1]);\r\n                        var firstComma = filterData.indexOf(',');\r\n                        var includeDescendants;\r\n                        var key;\r\n                        if (firstComma != -1)\r\n                        {\r\n                            includeDescendants = filterData.substr(0,firstComma);\r\n                            termId = filterData.substr(firstComma+1, filterData.length);\r\n                        }\r\n                        else\r\n                        {\r\n                            includeDescendants = filterData;\r\n                            filterData = '';\r\n                            key = '';\r\n                        }\r\n                        if (includeDescendants != null && includeDescendants == '1')\r\n                        {\r\n                            text = '" + SPEncode.ScriptEncode(Resources.GetString("FilterMenueExcludeDescendants")) + "';\r\n                            isIncludeDescendants = true;\r\n                        }\r\n                    }\r\n                }\r\n                includeMenu=window.parent.CAMOpt(parentMenu, text, \"javascript:alert('Menu not set');\", '" + CommonUtilities.LayoutsVersionUrl + "images/' + (isIncludeDescendants?'IncludeDescendantsSelected':'IncludeDescendants') + '.png');\r\n                if (enabled)\r\n                {\r\n                    var descendantUrl = GetFilterString(view, fieldName, descendantsKey, termId, !isIncludeDescendants);\r\n                    if (descendantUrl.length < 2048)\r\n                    {\r\n                        includeMenu.setAttribute('onMenuClick', \"javascript:window.parent.HandleFilter(window.parent.event, '\"+STSScriptEncode(descendantUrl)+\"')\");\r\n                    }\r\n                    else\r\n                    {\r\n                        enabled = false;\r\n                    }\r\n                }\r\n                includeMenu.setAttribute('enabled', enabled);\r\n            }\r\n\r\n            function GetFilterKey(fieldName)\r\n            {\r\n                var strUrl = window.parent.DeferCall('GetSource2', null, window.parent.ctxFilter != null ? window.parent.ctxFilter.clvp : null, true);\r\n                if (strUrl == null)\r\n                    strUrl = window.parent.window.location.href;\r\n                var url = strUrl;\r\n                var arrayField = url.match('FilterField([0-9]+)='+fieldName);\r\n                if (arrayField !=null)\r\n                {\r\n                    var index = arrayField[1];\r\n                    arrayField = url.match('FilterValue'+index+'=([^&]*)');\r\n                    if (arrayField != null)\r\n                    {\r\n                        var allKeys = unescapeProperly(arrayField[1]);\r\n                        if (allKeys != null)\r\n                        {\r\n                            var firstKey;\r\n                            var firstComma = allKeys.lastIndexOf(',');\r\n                            if (firstComma != -1)\r\n                            {\r\n                                firstKey = allKeys.substr(firstComma+1);\r\n                            }\r\n                            else\r\n                            {\r\n                                firstKey = allKeys;\r\n                            }\r\n                            return firstKey;\r\n                        }\r\n                    }\r\n                }\r\n\r\n                return '';\r\n            }\r\n\r\n            function CustomPopulateFilterMenu(parentMenu, parentList, frameIndex, view, fieldName)\r\n            {\r\n                parentMenu['hideMenu'] = true;\r\n                currentFilteredId = parentList.getAttribute('currentlyFilteredId');\r\n                isIncludeDescendants = parentList.getAttribute('isIncludeDescendants');\r\n                var escapedFieldName = escapeProperly(fieldName);\r\n                var descendantsKey = parentList.getAttribute('descendantsKey');\r\n                InsertDescendantMenu(parentMenu, escapedFieldName, view, descendantsKey);\r\n\r\n                var firstKey = GetFilterKey(escapedFieldName);\r\n                webServiceUrl = parentList.getAttribute('serviceUrl');\r\n                listId = parentList.getAttribute('listId');\r\n                fieldId = parentList.getAttribute('fieldId');\r\n                var filteredDescendants = PopulateFilterMenu(escapedFieldName, parentMenu, parentList, frameIndex, view, 1, firstKey);\r\n            }";
		}
		return "var listId;\r\n            var fieldId;\r\n            var currentFilteredId;\r\n            var webServiceUrl;\r\n            var currentFilterMenu;\r\n            var isIncludeDescendants;\r\n            function GetFilterString(view, fieldName, key, termId, localIncludeDescendants)\r\n            {\r\n                var strUrl = window.parent.DeferCall('GetSource2', null, window.parent.ctxFilter != null ? window.parent.ctxFilter.clvp : null);\r\n                if (strUrl == null)\r\n                    strUrl = window.parent.window.location.href;\r\n                var strDocUrl = CoreInvoke('CanonicalizeUrlEncodingCase',strUrl);\r\n                var curl = new CUrl(strDocUrl);\r\n                strDocUrl = curl.query;\r\n\r\n                // remove the paged part if any\r\n                strDocUrl = RemoveOnlyPagingArgs(strDocUrl);\r\n\r\n                viewGuid=window.parent.GetUrlKeyValue('View', true);\r\n                if (viewGuid=='')\r\n                {\r\n                    strDocUrl=window.parent.StURLSetVar2(strDocUrl, 'View', view);\r\n                    viewGuid=view;\r\n                }\r\n                if (view.toLowerCase() !=viewGuid.toLowerCase())\r\n                {\r\n                    var encodedView=escapeProperly(view);\r\n                    if (encodedView.toLowerCase() !=viewGuid.toLowerCase())\r\n                    {\r\n                        var pattern=/\\?[^?]*/i;\r\n                        var idxQuery=strDocUrl.indexOf('?');\r\n                        if (idxQuery !=-1)\r\n                            strDocUrl=strDocUrl.replace(pattern,'?View='+view);\r\n                        else\r\n                            strDocUrl=strDocUrl+'?View='+view;\r\n                    }\r\n                }\r\n                var arrayField=strDocUrl.match('FilterField([0-9]+)='+fieldName+'&');\r\n                if (!arrayField)\r\n                {\r\n                    var idxQuery=strDocUrl.indexOf('?');\r\n                    if (idxQuery !=-1)\r\n                        strDocUrl=strDocUrl+'&';\r\n                    else\r\n                        strDocUrl=strDocUrl+'?';\r\n                    i=0;\r\n                    do\r\n                    {\r\n                        i++;\r\n                        FilterArray=strDocUrl.match('FilterField'+i+'=[^&]*');\r\n                    } while (FilterArray);\r\n                    var filterDataRegEx = new RegExp('FilterData'+i+'=[^&]*[&]*','g');\r\n                    strDocUrl = strDocUrl.replace(filterDataRegEx,'');\r\n                    if (!localIncludeDescendants)\r\n                    {\r\n                        strDocUrl=strDocUrl+'FilterField'+i+'='+fieldName+'&FilterValue'+i+'='+escapeProperly(key)+'&FilterOp'+i+'=In&FilterLookupId'+i+'=1&FilterData'+i+'=0%2C'+escapeProperly(termId);\r\n                    }\r\n                    else\r\n                    {\r\n                        strDocUrl=strDocUrl+'FilterField'+i+'='+fieldName+'&FilterValue'+i+'='+escapeProperly(key)+'&FilterOp'+i+'=In&FilterLookupId'+i+'=1&FilterData'+i+'=1%2C'+escapeProperly(termId);\r\n                    }\r\n                    strDocUrl=strDocUrl.replace('Filter=1&', '');\r\n                }\r\n                else\r\n                {\r\n                    filterNo=parseInt(arrayField[1]);\r\n                    var arrayValue=strDocUrl.match('FilterValue'+filterNo+'=[^&]*');\r\n                    if (arrayValue)\r\n                    {\r\n                        if (!localIncludeDescendants)\r\n                            strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterValue'+filterNo+'='+escapeProperly(key));\r\n                        else\r\n                            strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterValue'+filterNo+'='+escapeProperly(key));\r\n                    }\r\n                    else\r\n                    {\r\n                        if (!localIncludeDescendants)\r\n                            strDocUrl = strDocUrl + '&FilterValue'+filterNo+'='+escapeProperly(key);\r\n                        else\r\n                            strDocUrl = strDocUrl + '&FilterValue'+filterNo+'='+escapeProperly(key);\r\n                    }\r\n\r\n                    var arrayValue=strDocUrl.match('FilterOp'+filterNo+'=[^&]*');\r\n                    if (arrayValue)\r\n                    {\r\n                        strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterOp'+filterNo+'=In');\r\n                    }\r\n                    else\r\n                    {\r\n                        strDocUrl = strDocUrl + '&FilterOp'+filterNo+'=In';\r\n                    }\r\n\r\n                    var arrayValue=strDocUrl.match('FilterLookupId'+filterNo+'=[^&]*');\r\n                    if (arrayValue)\r\n                    {\r\n                        strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterLookupId'+filterNo+'=1');\r\n                    }\r\n                    else\r\n                    {\r\n                        strDocUrl = strDocUrl + '&FilterLookupId'+filterNo+'=1';\r\n                    }\r\n\r\n                    var arrayValue=strDocUrl.match('FilterData'+filterNo+'=[^&]*');\r\n                    if (arrayValue)\r\n                    {\r\n                        if (!localIncludeDescendants)\r\n                            strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterData'+filterNo+'=0%2C'+escapeProperly(termId));\r\n                        else\r\n                            strDocUrl=strDocUrl.replace(arrayValue[0], 'FilterData'+filterNo+'=1%2C'+escapeProperly(termId));\r\n                    }\r\n                    else\r\n                    {\r\n                        if (!localIncludeDescendants)\r\n                            strDocUrl = strDocUrl + 'FilterData'+filterNo+'=0%2C'+escapeProperly(termId);\r\n                        else\r\n                            strDocUrl = strDocUrl + 'FilterData'+filterNo+'=1%2C'+escapeProperly(termId);\r\n                    }\r\n\r\n                    strDocUrl=strDocUrl.replace('Filter=1&', '');\r\n                }\r\n                arrayField=strDocUrl.match('FilterField([0-9]+)=');\r\n                if (!arrayField)\r\n                    strDocUrl=strDocUrl+'&FilterClear=1';\r\n                else\r\n                    strDocUrl=strDocUrl.replace('&FilterClear=1', '');\r\n\r\n                curl.query = strDocUrl;\r\n                strDocUrl = curl.ToString();\r\n\r\n                var ich = strDocUrl.indexOf('?');\r\n                ich = strDocUrl.substr(ich + 1).indexOf('?');\r\n                if (ich >= 0)\r\n                    debugger;\r\n                return strDocUrl;\r\n            }\r\n\r\n            function SelectAndEngage(index)\r\n            {\r\n                for (i = 0 ; i < index ; i++)\r\n                {\r\n                    window.parent.MoveMenuSelection(currentFilterMenu, 1);\r\n                }\r\n                window.parent.EngageSelection(currentFilterMenu, false, false, true);\r\n            }\r\n\r\n            function ToggleVisibility(id)\r\n            {\r\n                // First find the node that was clicked\r\n                // then on the children (there deeper then parent, ie string is longer)\r\n                // open if it's parent is open\r\n                var found = false;\r\n                var opening;\r\n                var baseLength;\r\n                var currLength;\r\n                var currChange = true;\r\n                var currentHierarchy;\r\n                var currentLength;\r\n                for (var i=0;i<currentFilterMenu.childNodes.length;i++)\r\n                {\r\n                    if (found)\r\n                    {\r\n                        currentHierarchy = currentFilterMenu.childNodes[i].getAttribute('hierarchy');\r\n                        if (opening)\r\n                        {\r\n                            currentLength = currentHierarchy.length;\r\n                            if (currentLength > baseLength)\r\n                            {\r\n                                if (currChange)\r\n                                {\r\n                                    // Make it visible\r\n                                    currentFilterMenu.childNodes[i].style.display = '';\r\n                                    // if plus, set currChange false, set currLength to length\r\n                                    if (currentHierarchy.indexOf('+') != -1)\r\n                                    {\r\n                                        currChange = false;\r\n                                        currLength = currentLength;\r\n                                    }\r\n                                    // else continue\r\n                                }\r\n                                else if (currentLength <= currLength)\r\n                                {\r\n                                    // Make it visible\r\n                                    currentFilterMenu.childNodes[i].style.display = '';\r\n                                    // if plus, set currChange false, set currLength to length\r\n                                    if (currentHierarchy.indexOf('+') != -1)\r\n                                    {\r\n                                        currChange= false;\r\n                                        currLength = currentLength;\r\n                                    }\r\n                                    // else set currChange to true\r\n                                    else\r\n                                    {\r\n                                        currChange = true;\r\n                                    }\r\n                                }\r\n                            }\r\n                            else\r\n                            {\r\n                                // Stop processing by setting found to false\r\n                                found = false;\r\n                            }\r\n                        }\r\n                        else\r\n                        {\r\n                            if (currentHierarchy.length > baseLength)\r\n                            {\r\n                                currentFilterMenu.childNodes[i].style.display = 'none';\r\n                            }\r\n                            else\r\n                            {\r\n                                found = false;\r\n                            }\r\n                        }\r\n                    }\r\n                    if (!found && currentFilterMenu.childNodes[i].id == id)\r\n                    {\r\n                        found = true;\r\n                        var spaces = currentFilterMenu.childNodes[i].getAttribute('spaces');\r\n                        var hierarchy = currentFilterMenu.childNodes[i].getAttribute('hierarchy');\r\n                        if (hierarchy.indexOf('+') != -1)\r\n                        {\r\n                            currentFilterMenu.childNodes[i].setAttribute('hierarchy', spaces + '- ');\r\n                            opening = true;\r\n                        }\r\n                        else\r\n                        {\r\n                            currentFilterMenu.childNodes[i].setAttribute('hierarchy', spaces + '+ ');\r\n                            opening = false;\r\n                        }\r\n                        baseLength = hierarchy.length;\r\n                    }\r\n                }\r\n                currentFilterMenu._onDestroy=null;\r\n                window.parent.OMenu(currentFilterMenu, window.parent.filterTable, true, null, -1);\r\n                currentFilterMenu._onDestroy=window.parent.OnMouseOutFilter;\r\n            }\r\n\r\n            function SetCallbackFunctions()\r\n            {\r\n                if (!(window.parent.onSuccessCallbackFunction))\r\n                {\r\n                    ExecuteScriptText(GetCallbackFunctionStrings());\r\n                }\r\n\r\n                if (!(window.parent.onSuccessCallbackFunction))\r\n                {\r\n                    alert('Script did not load in parent window');\r\n                }\r\n            }\r\n\r\n            function GetCallbackFunctionStrings()\r\n            {\r\n                return 'function onSuccessCallbackFunction(result, userContext)' +\r\n                   '{' +\r\n                        \"var level = userContext['level'];\" +\r\n                        \"var view = userContext['view'];\" +\r\n                        \"var id = userContext['id'];\" +\r\n                        \"var filterField = userContext['fieldName'];\" +\r\n                        \"var frameIndex = userContext['frameIndex'];\" +\r\n                        \"var paging = userContext['paging'];\" +\r\n                        \"var filterMenu = userContext['currentFilterMenu'];\" +\r\n                        'if (filterMenu != null)' +\r\n                        '{' +\r\n                            \"if (filterTable != null && filterTable.getAttribute('Name') != null)\" +\r\n                            '{' +\r\n                            \"    var iframe=document.getElementById('FilterIframe'+filterTable.getAttribute('CtxNum')); \" +\r\n                            '    if (iframe != null)' +\r\n                            '    {' +\r\n                            '        var iframeDoc=null;' +\r\n                            '        if (iframe.contentDocument)' +\r\n                            '        {' +\r\n                            '            iframeDoc=iframe.contentDocument;' +\r\n                            '        }' +\r\n                            '        else if (iframe.contentWindow && iframe.contentWindow.document)' +\r\n                            '        {' +\r\n                            '            iframeDoc=iframe.contentWindow.document;' +\r\n                            '        }' +\r\n                            '        else if (iframe.document)' +\r\n                            '        {' +\r\n                            '            iframeDoc=iframe.document;' +\r\n                            '        }' +\r\n                            '        var localPop;' +\r\n                            '        if (iframeDoc && iframeDoc.parentWindow && iframeDoc.parentWindow.PopulateFilterMenu)' +\r\n                                     '{' +\r\n                                        'localPop = iframeDoc.parentWindow.PopulateFilterMenu;' +\r\n                                     '}' +\r\n                                     'else if (iframeDoc && iframeDoc.defaultView && iframeDoc.defaultView.PopulateFilterMenu)' +\r\n                                     '{' +\r\n                                        'localPop = iframeDoc.defaultView.PopulateFilterMenu;' +\r\n                                     '}' +\r\n                            '        if (localPop)' +\r\n                            '        {' +\r\n                            \"          var receivedData = iframeDoc.createElement('SPAN'); \" +\r\n                            '           receivedData.innerHTML = result; ' +\r\n                            '           iframeDoc.body.appendChild(receivedData);' +\r\n                            '            receivedData = iframeDoc.body.lastChild.firstChild;' +\r\n                                        \"localPop(filterField, filterMenu, receivedData, frameIndex, view, level, '', paging == 'true'?'page' + id:id); \" +\r\n                                        'var menus;' +\r\n                                        \"if (paging == 'false')\" +\r\n                                        '{' +\r\n                                            'menus = document.getElementsByName(id);' +\r\n                                        '}' +\r\n                                        'else' +\r\n                                        '{' +\r\n                                            \"menus = document.getElementsByName('page' + id);\" +\r\n                                        '}' +\r\n                                        'if (menus != null)' +\r\n                                        '{' +\r\n                                            'for (var i = menus.length - 1; i >= 0 ; i--)' +\r\n                                            '{' +\r\n                                                'var menu = menus[i];' +\r\n                                                'if (menu != null)' +\r\n                                                '{' +\r\n                                                    \"if (paging == 'false')\" +\r\n                                                    '{' +\r\n                                                        \"   var spaces = menu.getAttribute('spaces');\" +\r\n                                                        \"   menu.removeAttribute('hierarchy');\" +\r\n                                                        \"   menu.setAttribute('hierarchy', spaces + '- ');\" +\r\n                                                    '}' +\r\n                                                    'else' +\r\n                                                    '{' +\r\n                                                        'menu.parentNode.removeChild(menu);' +\r\n                                                    '}' +\r\n                                                '}' +\r\n                                            '}' +\r\n                                        '}' +\r\n\"else alert('No values with: ' + id);\" +\r\n                            '           filterMenu._onDestroy= null;' +\r\n                            '           OMenu(filterMenu, filterTable, true, null, -1);' +\r\n                            '           filterMenu._onDestroy=OnMouseOutFilter;' +\r\n                           '        }' +\r\n\"else alert('no populate filter menu');\" +\r\n                            '    }' +\r\n\"else alert('no IFrame');\" +\r\n                            '}' +\r\n\"else alert('no filter table');\" +\r\n                        '}' +\r\n\"else alert('no filter menu');\" +\r\n                      '}' +\r\n                       'function onFailedCallbackFunction(result){alert(result);}';\r\n            }\r\n\r\n            function ExecuteScriptText(script)\r\n            {\r\n                    var elem = parent.window.document.createElement('SCRIPT');\r\n                    elem.setAttribute('type', 'text/javascript');\r\n                    if (parent.window.browseris.safari)\r\n                    {\r\n                        elem.innerHTML = script;\r\n                    }\r\n                    else\r\n                    {\r\n                        elem.text = script;\r\n                    }\r\n                    window.parent.document.body.appendChild(elem);\r\n            }\r\n\r\n            function PagingPopulateFilterMenu(filterField, id, level, frameIndex, view)\r\n            {\r\n                SetCallbackFunctions();\r\n\r\n                var context = {};\r\n                context['level'] = level;\r\n                context['view'] = view;\r\n                context['id'] = id;\r\n                context['fieldName'] = filterField;\r\n                context['frameIndex'] = frameIndex;\r\n                context['paging'] = 'true';\r\n                context['currentFilterMenu'] = currentFilterMenu;\r\n\r\n                var parameters = {};\r\n                parameters['listId'] = listId;\r\n                parameters['fieldId'] = fieldId;\r\n                parameters['termId'] = id;\r\n                parameters['currentFilteredId'] = currentFilteredId;\r\n                parameters['isIncludeDescendants'] = isIncludeDescendants;\r\n                window.parent.Sys.Net.WebServiceProxy.invoke(webServiceUrl, 'GetRestOfFilteringHierarchy', false, parameters, window.parent.Function.createDelegate(context, window.parent.onSuccessCallbackFunction), window.parent.Function.createDelegate(context, window.parent.onFailedCallbackFunction), context);\r\n            }\r\n\r\n            function DelayedPopulateFilterMenu(filterField, id, level, frameIndex, view)\r\n            {\r\n                var menus=window.parent.document.getElementsByName(id);\r\n                if (menus != null)\r\n                {\r\n                    for (var i = 0 ; i < menus.length; i++)\r\n                    {\r\n                        var menu = menus[i];\r\n                        if (menu != null)\r\n                        {\r\n                            menu.removeAttribute('onExpand');\r\n                            if (window.parent.document.parentWindow)\r\n                            {\r\n                                menu.setAttribute('onExpand', \"javascript:window.frames['\" + frameIndex + \"'].document.parentWindow.ToggleVisibility('\" + id + \"')\");\r\n                            }\r\n                            else\r\n                            {\r\n                                menu.setAttribute('onExpand', \"javascript:window.frames['\" + frameIndex + \"'].document.defaultView.ToggleVisibility('\" + id + \"')\");\r\n                            }\r\n                        }\r\n                    }\r\n                    SetCallbackFunctions();\r\n\r\n                    var context = {};\r\n                    context['level'] = level;\r\n                    context['view'] = view;\r\n                    context['id'] = id;\r\n                    context['fieldName'] = filterField;\r\n                    context['frameIndex'] = frameIndex;\r\n                    context['paging'] = 'false';\r\n                    context['currentFilterMenu'] = currentFilterMenu;\r\n\r\n                    var parameters = {};\r\n                    parameters['listId'] = listId;\r\n                    parameters['fieldId'] = fieldId;\r\n                    parameters['termId'] = id;\r\n                    parameters['currentFilteredId'] = currentFilteredId;\r\n                    parameters['isIncludeDescendants'] = isIncludeDescendants;\r\n                    window.parent.Sys.Net.WebServiceProxy.invoke(webServiceUrl, 'GetNextFilteringHierarchy', false, parameters, window.parent.Function.createDelegate(context, window.parent.onSuccessCallbackFunction), window.parent.Function.createDelegate(context, window.parent.onFailedCallbackFunction), context);\r\n\r\n                }\r\n                else\r\n                {\r\n                    alert('menu == null');\r\n                }\r\n            }\r\n\r\n            function InsertAfter(parentMenu, mi, insertAfter, previousTermsAdded)\r\n            {\r\n                if (insertAfter != null)\r\n                {\r\n                    var found = false;\r\n                    for (var i=0;i<parentMenu.childNodes.length;i++)\r\n                    {\r\n                        var id=parentMenu.childNodes[i].id;\r\n                        if (id == insertAfter && parentMenu.childNodes.length > (i + 1 + previousTermsAdded))\r\n                        {\r\n                            parentMenu.childNodes[i+1].parentNode.insertBefore(mi, parentMenu.childNodes[i+1+previousTermsAdded]);\r\n                            found = true;\r\n                            break;\r\n                        }\r\n                    }\r\n                    if (!found)\r\n                    {\r\n                        window.parent.AChld(parentMenu,mi);\r\n                    }\r\n                }\r\n                else\r\n                {\r\n                    window.parent.AChld(parentMenu, mi);\r\n                }\r\n            }\r\n\r\n            function PopulateFilterMenu(filterField, parentMenu, parentList, frameIndex, view, level, firstKey, insertAfter)\r\n            {\r\n                    var returnVal = '';\r\n\r\n                    var nodesInserted = 0;\r\n                    var currNode = parentList.firstChild;\r\n                    var newLevel = Number(level) + 1;\r\n                    while (currNode != null)\r\n                    {\r\n                        var key = currNode.innerHTML;\r\n                        if (key == '')\r\n                        {\r\n                            key = '0';\r\n                        }\r\n                        currNode = currNode.nextSibling;\r\n                        if (currNode != null)\r\n                        {\r\n                            var strMenuText = currNode.innerHTML;\r\n                            currNode = currNode.nextSibling;\r\n                            if (currNode != null)\r\n                            {\r\n                                var hasChildren = currNode.innerHTML;\r\n                                currNode = currNode.nextSibling;\r\n                                if (currNode != null)\r\n                                {\r\n                                    var highLight = currNode.innerHTML;\r\n                                    currNode = currNode.nextSibling;\r\n                                    if (currNode != null)\r\n                                    {\r\n                                        var termId = currNode.innerHTML;\r\n                                        currNode = currNode.nextSibling;\r\n\r\n                                        if (hasChildren)\r\n                                        {\r\n                                            var strFilterUrl=\"javascript:window.parent.HandleFilter(window.parent.event, '\"+ STSScriptEncode(GetFilterString(view, filterField, key, termId, isIncludeDescendants))+\"')\";\r\n                                            var mi = window.parent.CMOpt(strMenuText, strFilterUrl);\r\n                                            mi.id = termId;\r\n                                            mi.name = termId;\r\n                                            var spaces = '';\r\n                                            var j = 0;\r\n                                            for (j=1 ; j < level ; j++)\r\n                                            {\r\n                                                spaces = spaces + '&nbsp;';\r\n                                            }\r\n                                            mi.setAttribute('spaces', spaces);\r\n\r\n                                            var command;\r\n\r\n                                            if (window.parent.document.parentWindow)\r\n                                            {\r\n                                                command = \"javascript:window.frames['\" + frameIndex + \"'].document.parentWindow.DelayedPopulateFilterMenu('\" + filterField + \"','\" + termId + \"','\" + newLevel + \"','\" + frameIndex + \"','\" + view + \"', \" + isIncludeDescendants + \")\";\r\n                                            }\r\n                                            else\r\n                                            {\r\n                                                command = \"javascript:window.frames['\" + frameIndex + \"'].document.defaultView.DelayedPopulateFilterMenu('\" + filterField + \"','\" + termId + \"','\" + newLevel + \"','\" + frameIndex + \"','\" + view + \"', \" + isIncludeDescendants + \")\";\r\n                                            }\r\n                                            mi.setAttribute('name',termId);\r\n                                            mi.setAttribute('onExpand', command);\r\n                                            mi.setAttribute('hierarchy', spaces + '+ ');\r\n                                            InsertAfter(parentMenu, mi, insertAfter, nodesInserted++);\r\n                                        }\r\n                                        else\r\n                                        {\r\n                                            var strFilterUrl=\"javascript:window.parent.HandleFilter(window.parent.event, '\"+\tSTSScriptEncode(GetFilterString(view, filterField, key, termId, isIncludeDescendants))+\"')\";\r\n                                            var spaces = ' ';\r\n                                            var j = 0;\r\n                                            for (j=0 ; j < level ; j++)\r\n                                            {\r\n                                                spaces = spaces + '&nbsp;';\r\n                                            }\r\n                                            var mi=window.parent.CMOpt(strMenuText, strFilterUrl);\r\n                                            mi.setAttribute('spaces', spaces);\r\n                                            mi.setAttribute('hierarchy', spaces);\r\n                                            InsertAfter(parentMenu, mi, insertAfter, nodesInserted++);\r\n                                        }\r\n\r\n                                        if (highLight)\r\n                                        {\r\n                                            mi.setAttribute('checked', 'true');\r\n                                        }\r\n                                    }\r\n                                }\r\n                            }\r\n                        }\r\n                    }\r\n                    var paged = parentList.getAttribute('paging');\r\n                    var lastTermId = parentList.getAttribute('lastTermId');\r\n                    if (paged == 'true')\r\n                    {\r\n                        var mi = window.parent.CMOpt('', '');\r\n                        mi.id = 'page' + lastTermId;\r\n                        mi.name = 'page' + lastTermId;\r\n                        var spaces = '';\r\n                        var j = 0;\r\n                        for (j=1 ; j < level ; j++)\r\n                        {\r\n                            spaces = spaces + '&nbsp;';\r\n                        }\r\n                        if (window.parent.document.parentWindow)\r\n                        {\r\n                            command = \"javascript:window.frames['\" + frameIndex + \"'].document.parentWindow.PagingPopulateFilterMenu('\" + filterField + \"','\" + lastTermId + \"','\" + level + \"','\" + frameIndex + \"','\" + view + \"', \" + !isIncludeDescendants + \")\";\r\n                        }\r\n                        else\r\n                        {\r\n                            command = \"javascript:window.frames['\" + frameIndex + \"'].document.defaultView.PagingPopulateFilterMenu('\" + filterField + \"','\" + lastTermId + \"','\" + level + \"','\" + frameIndex + \"','\" + view + \"', \" + !isIncludeDescendants + \")\";\r\n                        }\r\n                        mi.setAttribute('name','page' + lastTermId);\r\n                        mi.setAttribute('onExpand', command);\r\n                        mi.setAttribute('spaces', spaces);\r\n                        mi.setAttribute('hierarchy', spaces + 'More');\r\n                        InsertAfter(parentMenu, mi, insertAfter, nodesInserted++);\r\n                    }\r\n\r\n                    return returnVal;\r\n            }\r\n\r\n            var includeMenu;\r\n\r\n            function InsertDescendantMenu(parentMenu, fieldName, view, descendantsKey)\r\n            {\r\n                var enabled = false;\r\n                isIncludeDescendants = false;\r\n                var text = '" + SPEncode.ScriptEncode(Resources.GetString("FilterMenueIncludeDescendants")) + "';\r\n                currentFilterMenu = window.parent.currentFilterMenu;\r\n\r\n                var strUrl = window.parent.DeferCall('GetSource2', null, window.parent.ctxFilter != null ? window.parent.ctxFilter.clvp : null);\r\n                if (strUrl == null)\r\n                    strUrl = window.parent.window.location.href;\r\n                var url = strUrl;\r\n                var arrayField = url.match('FilterField([0-9]+)='+fieldName);\r\n                if (arrayField !=null)\r\n                {\r\n                    var index = arrayField[1];\r\n                    enabled = true;\r\n                    arrayField = url.match('FilterData'+index+'=([^&]*)');\r\n                    if (arrayField)\r\n                    {\r\n                        filterData = unescapeProperly(arrayField[1]);\r\n                        var firstComma = filterData.indexOf(',');\r\n                        var includeDescendants;\r\n                        var key;\r\n                        if (firstComma != -1)\r\n                        {\r\n                            includeDescendants = filterData.substr(0,firstComma);\r\n                            termId = filterData.substr(firstComma+1, filterData.length);\r\n                        }\r\n                        else\r\n                        {\r\n                            includeDescendants = filterData;\r\n                            filterData = '';\r\n                            key = '';\r\n                        }\r\n                        if (includeDescendants != null && includeDescendants == '1')\r\n                        {\r\n                            text = '" + SPEncode.ScriptEncode(Resources.GetString("FilterMenueExcludeDescendants")) + "';\r\n                            isIncludeDescendants = true;\r\n                        }\r\n                    }\r\n                }\r\n                includeMenu=window.parent.CAMOpt(parentMenu, text, \"javascript:alert('Menu not set');\", '/_layouts/images/' + (isIncludeDescendants?'IncludeDescendantsSelected':'IncludeDescendants') + '.png');\r\n                if (enabled)\r\n                {\r\n                    var descendantUrl = GetFilterString(view, fieldName, descendantsKey, termId, !isIncludeDescendants);\r\n                    if (descendantUrl.length < 2048)\r\n                    {\r\n                        includeMenu.setAttribute('onMenuClick', \"javascript:window.parent.HandleFilter(window.parent.event, '\"+STSScriptEncode(descendantUrl)+\"')\");\r\n                    }\r\n                    else\r\n                    {\r\n                        enabled = false;\r\n                    }\r\n                }\r\n                includeMenu.setAttribute('enabled', enabled);\r\n            }\r\n\r\n            function GetFilterKey(fieldName)\r\n            {\r\n                var strUrl = window.parent.DeferCall('GetSource2', null, window.parent.ctxFilter != null ? window.parent.ctxFilter.clvp : null);\r\n                if (strUrl == null)\r\n                    strUrl = window.parent.window.location.href;\r\n                var url = strUrl;\r\n                var arrayField = url.match('FilterField([0-9]+)='+fieldName);\r\n                if (arrayField !=null)\r\n                {\r\n                    var index = arrayField[1];\r\n                    arrayField = url.match('FilterValue'+index+'=([^&]*)');\r\n                    if (arrayField != null)\r\n                    {\r\n                        var allKeys = unescapeProperly(arrayField[1]);\r\n                        if (allKeys != null)\r\n                        {\r\n                            var firstKey;\r\n                            var firstComma = allKeys.lastIndexOf(',');\r\n                            if (firstComma != -1)\r\n                            {\r\n                                firstKey = allKeys.substr(firstComma+1);\r\n                            }\r\n                            else\r\n                            {\r\n                                firstKey = allKeys;\r\n                            }\r\n                            return firstKey;\r\n                        }\r\n                    }\r\n                }\r\n\r\n                return '';\r\n            }\r\n\r\n            function CustomPopulateFilterMenu(parentMenu, parentList, frameIndex, view, fieldName)\r\n            {\r\n                currentFilteredId = parentList.getAttribute('currentlyFilteredId');\r\n                isIncludeDescendants = parentList.getAttribute('isIncludeDescendants');\r\n                var escapedFieldName = escapeProperly(fieldName);\r\n                var descendantsKey = parentList.getAttribute('descendantsKey');\r\n                InsertDescendantMenu(parentMenu, escapedFieldName, view, descendantsKey);\r\n\r\n                var firstKey = GetFilterKey(escapedFieldName);\r\n                webServiceUrl = parentList.getAttribute('serviceUrl');\r\n                listId = parentList.getAttribute('listId');\r\n                fieldId = parentList.getAttribute('fieldId');\r\n                var filteredDescendants = PopulateFilterMenu(escapedFieldName, parentMenu, parentList, frameIndex, view, 1, firstKey);\r\n            }";
	}

	private string GetFilterHtml(TermStore termStore, TermSet termSet, Term parentTerm, Guid startingId, Guid filteredId, bool includeCurrentTerm, bool isIncludeDescendants)
	{
		bool tickAll = false;
		if (isIncludeDescendants && parentTerm != null)
		{
			if (parentTerm.Id == filteredId)
			{
				tickAll = true;
			}
			else if (filteredId != Guid.Empty)
			{
				Term term = termSet.GetTerm(filteredId);
				if (parentTerm.GetIsDescendantOf(term))
				{
					tickAll = true;
				}
			}
		}
		bool hasMoreItemsAfter = true;
		StringBuilder stringBuilder = new StringBuilder();
		Guid lastId = Guid.Empty;
		Guid currentNodeId = startingId;
		bool hasMoreItemsBefore;
		TermCollection termCollection = ((parentTerm != null) ? parentTerm.GetTerms(currentNodeId, 20, includeCurrentTerm, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter) : termSet.GetTerms(currentNodeId, 20, includeCurrentTerm, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter));
		GetInnerFilterHtmlFromCollection(termStore, termCollection, stringBuilder, filteredId, tickAll, isIncludeDescendants, out lastId);
		if (termCollection.Count > 0)
		{
			currentNodeId = termCollection[checked(termCollection.Count - 1)].Id;
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append("<ul paging='");
		stringBuilder2.Append(hasMoreItemsAfter ? "true" : "false");
		stringBuilder2.Append("' lastTermId='");
		stringBuilder2.Append(lastId.ToString());
		stringBuilder2.Append("'>");
		stringBuilder2.Append(stringBuilder.ToString());
		stringBuilder2.Append("</ul>");
		return stringBuilder2.ToString();
	}

	internal string GetNextPageFilteringHtml(Guid termId, Guid currentFilteredId, bool isIncludeDescendants)
	{
		TaxonomySession taxonomySession = new TaxonomySession(Site);
		TermStore termStore = taxonomySession.TermStores[SspId];
		TermSet termSet = termStore.GetTermSet(TermSetId);
		Term term = termSet.GetTerm(termId);
		Term parentTerm = null;
		if (term != null)
		{
			parentTerm = term.Parent;
		}
		return GetFilterHtml(termStore, termSet, parentTerm, termId, currentFilteredId, includeCurrentTerm: false, isIncludeDescendants);
	}

	private void GetInnerFilterHtmlFromCollection(TermStore termStore, TermCollection childTerms, StringBuilder sb, Guid filteredId, bool tickAll, bool isIncludeDescendants, out Guid lastId)
	{
		lastId = Guid.Empty;
		foreach (Term childTerm in childTerms)
		{
			AppendChildrenTableData(termStore, sb, childTerm, filteredId, tickAll, isIncludeDescendants);
			lastId = childTerm.Id;
		}
	}

	internal string GetFilteringHtml(Guid termId, Guid currentFilteredId, bool isIncludeDescendants)
	{
		TaxonomySession taxonomySession = new TaxonomySession(Site);
		TermStore termStore = taxonomySession.TermStores[SspId];
		TermSet termSet = termStore.GetTermSet(TermSetId);
		Term term = termSet.GetTerm(termId);
		return GetFilterHtml(termStore, termSet, term, Guid.Empty, currentFilteredId, includeCurrentTerm: true, isIncludeDescendants);
	}

	private void GetFilterData(string queryString, out bool isIncludeDescendants, out Guid currentlyFilteredId)
	{
		isIncludeDescendants = false;
		currentlyFilteredId = Guid.Empty;
		Regex regex = new Regex("FilterField([0-9]+)=" + SPHttpUtility.UrlKeyValueEncode(((SPField)this).InternalName) + "&");
		Match match = regex.Match(queryString);
		if (!match.Success)
		{
			return;
		}
		Regex regex2 = new Regex("FilterData" + match.Groups[1].Value + "=([^&]*)[&]*");
		Match match2 = regex2.Match(queryString);
		if (!match2.Success)
		{
			return;
		}
		string text = SPHttpUtility.UrlPathDecode(match2.Groups[1].Value, true);
		string[] array = text.Split(',');
		if (array.Length == 2)
		{
			isIncludeDescendants = array[0].Equals("1");
			try
			{
				currentlyFilteredId = new Guid(array[1]);
			}
			catch (FormatException)
			{
			}
		}
	}

	public static string GetFilteringHtml(string filterValues, SPField field, string queryStr)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		checked
		{
			if (field is TaxonomyField taxonomyField && !string.IsNullOrEmpty(filterValues) && !taxonomyField.IsKeyword)
			{
				taxonomyField.GetFilterData(queryStr, out var isIncludeDescendants, out var currentlyFilteredId);
				SPSite val = new SPSite(taxonomyField.Fields.Web.Site.ID);
				try
				{
					TaxonomySession taxonomySession = new TaxonomySession(val);
					TermStore termStore = taxonomySession.TermStores[taxonomyField.SspId];
					TermSet termSet = termStore.GetTermSet(taxonomyField.TermSetId);
					bool hasMoreItemsAfter = true;
					bool flag = false;
					int num = 0;
					Guid lastId = Guid.Empty;
					bool includingCurrentNode = true;
					StringBuilder stringBuilder = new StringBuilder();
					TermCollection termCollection = null;
					bool hasMoreItemsBefore;
					if (taxonomyField.AnchorId != Guid.Empty)
					{
						Term term = termStore.GetTerm(taxonomyField.TermSetId, taxonomyField.AnchorId);
						if (term != null)
						{
							termCollection = term.GetTerms(lastId, 20 - num, includingCurrentNode, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter);
						}
						else
						{
							termCollection = new TermCollection(new Collection<Term>());
							hasMoreItemsAfter = false;
						}
					}
					else
					{
						termCollection = termSet.GetTerms(lastId, 20 - num, includingCurrentNode, pagingforward: true, out hasMoreItemsBefore, out hasMoreItemsAfter);
					}
					includingCurrentNode = false;
					taxonomyField.GetInnerFilterHtmlFromCollection(termStore, termCollection, stringBuilder, currentlyFilteredId, tickAll: false, isIncludeDescendants, out lastId);
					if (termCollection.Count > 0)
					{
						lastId = termCollection[termCollection.Count - 1].Id;
					}
					StringBuilder stringBuilder2 = new StringBuilder();
					stringBuilder2.Append("<ul ID=\"diidFilterCustomTable\" listId=\"");
					stringBuilder2.Append(((SPField)taxonomyField).ParentList.ID.ToString());
					stringBuilder2.Append("\" currentlyFilteredId=\"");
					stringBuilder2.Append(currentlyFilteredId.ToString());
					stringBuilder2.Append("\" isIncludeDescendants=\"");
					stringBuilder2.Append(isIncludeDescendants ? "true" : "false");
					stringBuilder2.Append("\" fieldId=\"");
					stringBuilder2.Append(((SPField)taxonomyField).Id.ToString());
					stringBuilder2.Append("\" serviceUrl=\"");
					stringBuilder2.Append(TaxonomyInternalService.GetWebServiceUrl(taxonomyField.Web).AbsoluteUri);
					stringBuilder2.Append("\" paging=\"");
					stringBuilder2.Append((hasMoreItemsAfter || flag) ? "true" : "false");
					stringBuilder2.Append("\" lastTermId='");
					stringBuilder2.Append((lastId == Guid.Empty) ? string.Empty : lastId.ToString());
					stringBuilder2.Append("' descendantsKey=\"");
					if (currentlyFilteredId != Guid.Empty)
					{
						int[] wssIdsOfTerm = GetWssIdsOfTerm(val, taxonomyField.SspId, taxonomyField.TermSetId, currentlyFilteredId, !isIncludeDescendants, 500);
						if (wssIdsOfTerm.Length > 0)
						{
							bool flag2 = true;
							int[] array = wssIdsOfTerm;
							foreach (int num2 in array)
							{
								if (flag2)
								{
									flag2 = false;
								}
								else
								{
									stringBuilder2.Append(",");
								}
								stringBuilder2.Append(num2.ToString(CultureInfo.InvariantCulture));
							}
						}
						else
						{
							stringBuilder2.Append("0");
						}
					}
					stringBuilder2.Append("\">");
					stringBuilder2.Append(stringBuilder.ToString());
					stringBuilder2.Append("</ul>");
					return stringBuilder2.ToString();
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			return filterValues;
		}
	}

	private static bool GetGuidOfWssIdFromHiddenList(SPSite site, int id, bool elevateIfNecessary, out Guid termSetId, out Guid termId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Expected O, but got Unknown
		ULS.SendTraceTag(829978725u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The wssId could not be found in the cache, retreiving from hidden list");
		bool result = false;
		Guid guid = Guid.Empty;
		Guid guid2 = Guid.Empty;
		SPList val = null;
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.WexKmTrainBasedFlight))
		{
			SuppressAccessDeniedRedirectInScope val2 = new SuppressAccessDeniedRedirectInScope();
			try
			{
				val = GetLookupList(site);
				if (val != null)
				{
					SPListItem itemById = val.GetItemById(id);
					guid = new Guid((string)((SPItem)itemById)["IdForTerm"]);
					guid2 = new Guid((string)((SPItem)itemById)["IdForTermSet"]);
					result = true;
				}
				else
				{
					ULS.SendTraceTag(829978935u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "The taxonomy hidden lookuplist could not be found");
					result = false;
				}
			}
			catch (UnauthorizedAccessException)
			{
				if (elevateIfNecessary)
				{
					Guid localTermSetId = Guid.Empty;
					Guid localTermId = Guid.Empty;
					bool retVal = false;
					SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
					{
						//IL_0010: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Expected O, but got Unknown
						SPSite val3 = new SPSite(site.ID);
						try
						{
							retVal = GetGuidOfWssIdFromHiddenList(val3, id, elevateIfNecessary: false, out localTermSetId, out localTermId);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					});
					termSetId = localTermSetId;
					termId = localTermId;
					return retVal;
				}
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(829978934u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The wss id could not be found");
				result = false;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		else
		{
			try
			{
				val = GetLookupList(site);
			}
			catch (UnauthorizedAccessException)
			{
				if (elevateIfNecessary)
				{
					Guid localTermSetId2 = Guid.Empty;
					Guid localTermId2 = Guid.Empty;
					bool retVal2 = false;
					SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
					{
						//IL_0010: Unknown result type (might be due to invalid IL or missing references)
						//IL_0016: Expected O, but got Unknown
						SPSite val3 = new SPSite(site.ID);
						try
						{
							retVal2 = GetGuidOfWssIdFromHiddenList(val3, id, elevateIfNecessary: false, out localTermSetId2, out localTermId2);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					});
					termSetId = localTermSetId2;
					termId = localTermId2;
					return retVal2;
				}
			}
			if (val != null)
			{
				try
				{
					SPListItem itemById2 = val.GetItemById(id);
					guid = new Guid((string)((SPItem)itemById2)["IdForTerm"]);
					guid2 = new Guid((string)((SPItem)itemById2)["IdForTermSet"]);
					result = true;
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(829978934u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "The wss id could not be found");
					result = false;
				}
			}
			else
			{
				ULS.SendTraceTag(829978935u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "The taxonomy hidden lookuplist could not be found");
				result = false;
			}
		}
		termId = guid;
		termSetId = guid2;
		return result;
	}

	internal static bool GetGuidOfWssId(SPSite site, int id, out Guid termId)
	{
		termId = Guid.Empty;
		ULS.SendTraceTag(829978723u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Trying to get wss Id from cache");
		TaxonomySession taxonomySession = new TaxonomySession(site);
		foreach (TermStore termStore in taxonomySession.TermStores)
		{
			if (termStore.Cache.WssIdCache.TryGetTermSetAndTermId(site.ID, id, out var _, out termId))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool GetGuidOfWssId(SPSite site, Guid sspId, int id, out string termId)
	{
		termId = Guid.Empty.ToString();
		ULS.SendTraceTag(1634165552u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Trying to get wss Id from cache");
		TaxonomySession taxonomySession = new TaxonomySession(site);
		TermStore termStore = null;
		try
		{
			termStore = taxonomySession.TermStores[sspId];
		}
		catch (ArgumentException)
		{
		}
		if (termStore != null && termStore.Cache.WssIdCache.TryGetTermSetAndTermId(site.ID, id, out var termSet, out var termId2))
		{
			termId = termId2.ToString();
			return true;
		}
		bool guidOfWssIdFromHiddenList = GetGuidOfWssIdFromHiddenList(site, id, elevateIfNecessary: true, out termSet, out termId2);
		if (guidOfWssIdFromHiddenList)
		{
			if (termStore != null)
			{
				List<int> itemIds = null;
				TryGetWssIdsOfTerm(site, termStore, termSet, termId2, 100, out itemIds);
			}
			termId = termId2.ToString();
		}
		return guidOfWssIdFromHiddenList;
	}

	private static SPQuery BuildQueryForTerm(Guid term, int limit, bool useIndex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		StringBuilder stringBuilder = new StringBuilder("<View Scope=\"RecursiveAll\"><Query><Where><Eq><FieldRef Name=\"");
		stringBuilder.Append("IdForTerm");
		stringBuilder.Append("\"></FieldRef><Value Type=\"Text\">");
		stringBuilder.Append(term.ToString());
		stringBuilder.Append("</Value></Eq></Where>");
		stringBuilder.Append(useIndex ? ContentIterator.ItemEnumerationOrderByNVPField : ContentIterator.ItemEnumerationOrderByID);
		stringBuilder.Append("</Query></View>");
		val.ViewXml = stringBuilder.ToString();
		val.RowLimit = ((limit > 0) ? checked((uint)limit) : 0u);
		return val;
	}

	private static bool TryGetWssIdsOfTerm(SPSite site, TermStore termStore, Guid termSet, Guid term, int limit, out List<int> itemIds)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		if (termStore != null)
		{
			Term term2 = termStore.GetTerm(term);
			if (term2 != null)
			{
				term = term2.Id;
			}
		}
		if (termStore != null && termStore.Cache.WssIdCache.TryGetWssIds(site.ID, termSet, term, out itemIds))
		{
			if (itemIds != null)
			{
				return true;
			}
			return false;
		}
		ULS.SendTraceTag(829978977u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Trying to get taxonomy Guid from lookuplist");
		List<int> delegateItemIds = new List<int>();
		bool returnValue = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected O, but got Unknown
			SPSite val = new SPSite(site.ID);
			try
			{
				SPList lookupList = GetLookupList(val);
				if (lookupList != null)
				{
					bool indexed = lookupList.Fields.GetField("IdForTerm").Indexed;
					SPQuery val2 = BuildQueryForTerm(term, limit, indexed);
					SPListItemCollection items = lookupList.GetItems(val2);
					returnValue = false;
					if (((SPBaseCollection)items).Count > 0)
					{
						foreach (SPListItem item in (SPBaseCollection)items)
						{
							SPListItem val3 = item;
							Guid guid = new Guid(((SPItem)val3)["IdForTermSet"].ToString());
							if (guid == termSet)
							{
								delegateItemIds.Add(((SPItem)val3).ID);
								returnValue = true;
							}
						}
						if (termStore != null)
						{
							termStore.Cache.WssIdCache.Add(site.ID, termSet, term, delegateItemIds);
						}
					}
					if (!returnValue)
					{
						ULS.SendTraceTag(829978978u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Taxonomy Guid not found");
					}
					return;
				}
				ULS.SendTraceTag(829978980u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Hidden list did not exist when trying to get the WssId for a term");
				throw new MemberAccessException();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		itemIds = delegateItemIds;
		return returnValue;
	}

	internal bool GetWssIdsOfTerm(Guid localSspId, Guid termId, out List<int> itemIds)
	{
		SPSite site = Fields.Web.Site;
		itemIds = null;
		ULS.SendTraceTag(829978937u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Trying to get taxonomy Guid from cache");
		TaxonomySession taxonomySession = new TaxonomySession(Site);
		TermStore termStore = null;
		bool flag = false;
		if (localSspId == Guid.Empty)
		{
			Term term = taxonomySession.GetTerm(termId);
			if (term != null)
			{
				termStore = term.TermStore;
			}
			else
			{
				if (!IsKeyword || taxonomySession.OfflineTermStoreNames.Count == 0)
				{
					return false;
				}
				flag = true;
			}
		}
		else
		{
			try
			{
				termStore = taxonomySession.TermStores[localSspId];
			}
			catch (ArgumentException)
			{
				if (taxonomySession.OfflineTermStoreNames.Count > 0)
				{
					flag = true;
				}
			}
		}
		if (termStore != null || flag)
		{
			return TryGetWssIdsOfTerm(site, termStore, IsKeyword ? Guid.Empty : TermSetId, termId, 100, out itemIds);
		}
		return false;
	}

	internal string GetPathForTerm(Term term)
	{
		if (AnchorId != Guid.Empty)
		{
			Term term2 = term.TermStore.GetTerm(AnchorId);
			if (term2 != null)
			{
				return term.GetPath(term.TermStore.WorkingLanguage, term2.InternalId);
			}
			return string.Empty;
		}
		return term.GetPath(term.TermStore.WorkingLanguage);
	}

	internal static void UpdateHiddenListItem(SPListItem item, Term term, bool isKeywordField, ref List<int> listItemIdsForCatalogPush)
	{
		//IL_02b8: Expected O, but got Unknown
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Invalid comparison between Unknown and I4
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected O, but got Unknown
		ULS.SendTraceTag(829978983u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Updating item in hidden list");
		bool flag = false;
		bool flag2 = false;
		do
		{
			if (flag)
			{
				ULS.SendTraceTag(1884424u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Fetching latest version of hidden list item");
				SPList parentList = item.ParentList;
				item = parentList.GetItemByIdAllFields(((SPItem)item).ID);
			}
			flag = false;
			int defaultLanguage = term.TermStore.DefaultLanguage;
			if (term == null)
			{
				ULS.SendTraceTag(829978985u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "There was an invalid termID in the hidden list.  The hidden item was {0}", item.Path);
				return;
			}
			((SPItem)item)["IdForTermStore"] = term.TermStore.Id;
			((SPItem)item)["IdForTerm"] = term.Id;
			string text = (string)(((SPItem)item)["Title"] = term.GetDefaultLabel(defaultLanguage));
			((SPItem)item)["Term"] = term.GetDefaultLabel(defaultLanguage);
			if (isKeywordField)
			{
				((SPItem)item)["Path"] = text;
			}
			else
			{
				((SPItem)item)["Path"] = GetConcatenatedPath(term.GetPath());
			}
			string labelInfo = "";
			string pathInfo = "";
			term.GetSearchData(!isKeywordField, out pathInfo, out labelInfo);
			string strA = ((SPItem)item)["CatchAllData"] as string;
			((SPItem)item)["CatchAllData"] = pathInfo;
			if (string.CompareOrdinal(strA, ((SPItem)item)["CatchAllData"] as string) != 0)
			{
				listItemIdsForCatalogPush.Add(((SPItem)item).ID);
			}
			((SPItem)item)["CatchAllDataLabel"] = labelInfo;
			foreach (SPField item2 in (SPBaseCollection)item.ParentList.Fields)
			{
				SPField val = item2;
				if (val.Title.StartsWith("Term", StringComparison.Ordinal))
				{
					int result = 0;
					if (int.TryParse(val.Title.Substring("Term".Length), out result))
					{
						((SPItem)item)[val.Title] = term.GetEffectiveDefaultLabel(result);
					}
				}
				else
				{
					if (!val.Title.StartsWith("Path", StringComparison.Ordinal))
					{
						continue;
					}
					int result2 = 0;
					if (int.TryParse(val.Title.Substring("Path".Length), out result2))
					{
						if (isKeywordField)
						{
							((SPItem)item)[val.Title] = term.GetEffectiveDefaultLabel(result2);
						}
						else
						{
							((SPItem)item)[val.Title] = GetConcatenatedPath(term.GetPath(result2));
						}
					}
					else if (isKeywordField)
					{
						((SPItem)item)[val.Title] = term.GetEffectiveDefaultLabel(defaultLanguage);
					}
					else
					{
						((SPItem)item)[val.Title] = GetConcatenatedPath(term.GetPath());
					}
				}
			}
			try
			{
				((SPItem)item).Update();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				if (flag2 || (ex2.ErrorCode != -2130575339 && ex2.ErrorCode != -2130575305))
				{
					throw;
				}
				ULS.SendTraceTag(1884425u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Save conflict while updating the hidden list.  Retrying.");
				flag = true;
				flag2 = true;
			}
			if ((int)item.FileSystemObjectType == 1)
			{
				throw new InvalidOperationException();
			}
		}
		while (flag);
		ULS.SendTraceTag(829978987u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Item updated in hidden list");
	}

	private static string GetConcatenatedPath(string currentPath)
	{
		string text = RedelimitPath(currentPath);
		if (text.Length < 255)
		{
			return text;
		}
		string text2 = string.Empty;
		string text3 = string.Empty;
		string[] array = text.Split(':');
		bool flag = true;
		int num = 0;
		bool flag2 = false;
		string result = string.Empty;
		checked
		{
			while (!flag2)
			{
				string text4 = ((!flag) ? array[num] : array[array.Length - 1 - num]);
				if (string.IsNullOrEmpty(text2))
				{
					text2 = array[array.Length - 1];
				}
				else if (text4.Length + text3.Length + text2.Length + 6 < 255)
				{
					if (!flag)
					{
						text3 = (string.IsNullOrEmpty(text3) ? text4 : (text3 + ':' + text4));
					}
					else
					{
						text2 = text4 + ':' + text2;
					}
				}
				else
				{
					result = ((text3.Length != 0) ? (text3 + ':' + "..." + ':' + text2) : ((text2.Length >= 251) ? text2 : ("..." + ':' + text2)));
					flag2 = true;
				}
				if (!flag)
				{
					num++;
				}
				flag = !flag;
			}
			return result;
		}
	}

	private static string RedelimitPath(string path)
	{
		string result = path;
		if (!string.IsNullOrEmpty(path))
		{
			result = path.Replace(';', ':');
		}
		return result;
	}

	internal static int AddTaxonomyGuidToWss(SPSite site, Term term, bool isKeywordField)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(829978989u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adding term to hidden list");
		Guid termSetId;
		if (isKeywordField)
		{
			termSetId = Guid.Empty;
		}
		else
		{
			termSetId = term.TermSet.Id;
		}
		int itemId = -1;
		Guid siteId = site.ID;
		SPUtility.ValidateFormDigest();
		bool contentTypeSetInQueryString = false;
		bool flag = false;
		if (SPContext.Current != null)
		{
			contentTypeSetInQueryString = SPContext.Current.ContentTypeSetInQueryString;
			SPContext.Current.ContentTypeSetInQueryString = false;
			flag = true;
		}
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Expected O, but got Unknown
					SPSite val2 = new SPSite(siteId);
					try
					{
						val2.RootWeb.AllowUnsafeUpdates = true;
						itemId = AddTaxonomyGuidToWssCore(val2, term, termSetId, isKeywordField);
						List<int> wssIds = new List<int> { itemId };
						term.TermStore.Cache.WssIdCache.Add(site.ID, termSetId, term.Id, wssIds);
						val2.RootWeb.AllowUnsafeUpdates = false;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		finally
		{
			if (flag)
			{
				SPContext.Current.ContentTypeSetInQueryString = contentTypeSetInQueryString;
			}
		}
		return itemId;
	}

	internal static int AddTaxonomyGuidToWssCore(SPSite elevatedSite, Term term, Guid termSetId, bool isKeywordField)
	{
		SPList lookupList = GetLookupList(elevatedSite);
		List<int> listItemIdsForCatalogPush = new List<int>();
		TaxonomyFeatureReceiver.EnsureHiddenListFieldsIndexed(lookupList);
		SPListItem val = lookupList.AddItem();
		((SPItem)val)["IdForTerm"] = term.Id;
		((SPItem)val)["IdForTermSet"] = termSetId;
		UpdateHiddenListItem(val, term, isKeywordField, ref listItemIdsForCatalogPush);
		try
		{
			term.TermStore.AddUsedTerm(((SPPersistedObject)elevatedSite.WebApplication).Id, ((SPPersistedObject)elevatedSite.ContentDatabase).Id, elevatedSite.ID, termSetId, term.Id);
		}
		catch (TermStoreOperationException ex)
		{
			ULS.SendTraceTag(2885763u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "TermStoreOperationException: Failed to add used term to taxonomy service for site {0}. {1}", elevatedSite.Url, ex.ToString());
		}
		List<int> list = new List<int>();
		list.Add(((SPItem)val).ID);
		term.TermStore.Cache.WssIdCache.Add(elevatedSite.ID, termSetId, term.Id, list);
		return ((SPItem)val).ID;
	}

	internal static bool TryGetHiddenList(SPSite site, out SPList list)
	{
		list = null;
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null && rootWeb.Provisioned && ((StringDictionary)(object)rootWeb.Properties).ContainsKey("TaxonomyHiddenList"))
		{
			list = rootWeb.Lists[new Guid(((StringDictionary)(object)rootWeb.Properties)["TaxonomyHiddenList"])];
			return true;
		}
		return false;
	}

	internal static void EnsureHiddenListLCIDs(SPList hiddenList)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		ULS.SendTraceTag(1714845745u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Ensuring fields on hidden list of site {0}.", hiddenList.ParentWeb.Site.Url);
		try
		{
			foreach (SPLanguage item in (SPBaseCollection)SPLanguageSettings.GetGlobalInstalledLanguages(hiddenList.ParentWeb.Site.CompatibilityLevel))
			{
				SPLanguage val = item;
				int lCID = val.LCID;
				try
				{
					SPField field = hiddenList.Fields.GetField("Path" + val.LCID.ToString(CultureInfo.InvariantCulture));
					ULS.SendTraceTag(1714845746u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Found field {0}.", field.Title);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1714845747u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Adding field for LCID {0}.", lCID);
					hiddenList.Fields.Add("Term" + lCID.ToString(CultureInfo.InvariantCulture), (SPFieldType)2, false);
					hiddenList.Fields.Add("Path" + lCID.ToString(CultureInfo.InvariantCulture), (SPFieldType)2, false);
					hiddenList.Update();
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1714845748u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Failed to add field to hidden list in site {0}, error was {1}.", hiddenList.ParentWeb.Site.Url, ex2.Message);
		}
	}

	internal static void UpdateHiddenListColumns(SPList hiddenList, Dictionary<int, bool> languagesAdded)
	{
		//IL_0084: Expected O, but got Unknown
		ULS.SendTraceTag(829978997u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Updating columns on the hidden list");
		foreach (int key in languagesAdded.Keys)
		{
			try
			{
				hiddenList.Fields.Add("Term" + key.ToString(CultureInfo.InvariantCulture), (SPFieldType)2, false);
				hiddenList.Fields.Add("Path" + key.ToString(CultureInfo.InvariantCulture), (SPFieldType)2, false);
				hiddenList.Update();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1714845749u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Could not add LCID {0} to hidden list.  Error was {1}", key, ((Exception)(object)ex2).Message);
			}
			catch (ArgumentException ex3)
			{
				ULS.SendTraceTag(1714845750u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Could not add LCID {0} to hidden list.  Error was {1}", key, ex3.Message);
			}
			catch (InvalidOperationException ex4)
			{
				ULS.SendTraceTag(1714845751u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Could not add LCID {0} to hidden list.  Error was {1}", key, ex4.Message);
			}
		}
		ULS.SendTraceTag(829978998u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Updated columns on the hidden list");
	}

	internal static Guid GetLookupListId(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		if (((StringDictionary)(object)rootWeb.Properties).ContainsKey("TaxonomyHiddenList"))
		{
			try
			{
				return new Guid(((StringDictionary)(object)rootWeb.Properties)["TaxonomyHiddenList"]);
			}
			catch (FormatException)
			{
				ULS.SendTraceTag(1684173875u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Web HIDDEN_LIST_ID not a guid.");
			}
		}
		Guid empty = Guid.Empty;
		SPList lookupList = GetLookupList(site);
		return lookupList.ID;
	}

	private static SPList GetLookupListHelper(SPSite site)
	{
		SPWeb rootWeb = site.RootWeb;
		Guid value = Guid.Empty;
		if (!lookupListIDs.TryGetValue(site.ID, out value))
		{
			if (((StringDictionary)(object)rootWeb.Properties).ContainsKey("TaxonomyHiddenList"))
			{
				try
				{
					value = new Guid(((StringDictionary)(object)rootWeb.Properties)["TaxonomyHiddenList"]);
					lookupListIDs[site.ID] = value;
					try
					{
						return rootWeb.Lists[value];
					}
					catch (SPException)
					{
						ULS.SendTraceTag(1700881204u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Hidden list not found, creating new one.");
					}
					catch (ArgumentException)
					{
						ULS.SendTraceTag(1715037047u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Hidden list not found, creating new one.");
					}
				}
				catch (FormatException)
				{
					ULS.SendTraceTag(1684173876u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Web HIDDEN_LIST_ID not a guid.");
				}
			}
		}
		else
		{
			try
			{
				return rootWeb.Lists[value];
			}
			catch (SPException)
			{
				ULS.SendTraceTag(1701590897u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Hidden list not found, creating new one.");
			}
			catch (ArgumentException)
			{
				ULS.SendTraceTag(1715037048u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Hidden list not found, creating new one.");
			}
		}
		bool createdList = false;
		return TaxonomyFeatureReceiver.CreateHiddenList(rootWeb, out createdList);
	}

	internal static SPList GetLookupList(SPSite site)
	{
		bool catchAccessDeniedException = site.CatchAccessDeniedException;
		site.CatchAccessDeniedException = false;
		try
		{
			return GetLookupListHelper(site);
		}
		finally
		{
			site.CatchAccessDeniedException = catchAccessDeniedException;
		}
	}

	internal static void CheckAndRegisterTimerJob(SPWebApplication webApplication)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		CodeToRunElevated val = null;
		bool flag = false;
		foreach (SPJobDefinition item in (SPPersistedObjectCollection<SPJobDefinition>)(object)webApplication.JobDefinitions)
		{
			if (item is UpdateHiddenListJobDefinition)
			{
				if ((int)item.LockType == 2)
				{
					flag = true;
				}
				else
				{
					((SPPersistedObject)item).Delete();
				}
				break;
			}
		}
		if (flag)
		{
			return;
		}
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Expected O, but got Unknown
				ULS.SendTraceTag(829978999u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Adding timer job to web application");
				UpdateHiddenListJobDefinition updateHiddenListJobDefinition = new UpdateHiddenListJobDefinition("UpdateHiddenListJobDefinition", webApplication, null, (SPJobLockType)2);
				SPHourlySchedule val2 = new SPHourlySchedule();
				val2.BeginMinute = 0;
				val2.EndMinute = 59;
				((SPJobDefinition)updateHiddenListJobDefinition).Schedule = (SPSchedule)(object)val2;
				((SPPersistedObject)updateHiddenListJobDefinition).Update();
				ULS.SendTraceTag(829979000u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Added timer job to web application");
			};
		}
		SPSecurity.RunWithElevatedPrivileges(val);
	}

	private void AppendChildrenTableData(TermStore termStore, StringBuilder sb, Term term, Guid filteredId, bool tickAll, bool isIncludeDescendants)
	{
		bool flag = true;
		int[] array;
		if (isIncludeDescendants)
		{
			array = GetWssIdsOfTerm(Site, SspId, TermSetId, term.Id, includeDescendants: true, 500);
		}
		else
		{
			List<int> itemIds = null;
			array = ((!TryGetWssIdsOfTerm(Site, termStore, TermSetId, term.Id, 100, out itemIds)) ? new int[0] : itemIds.ToArray());
		}
		string text = string.Empty;
		flag = true;
		int[] array2 = array;
		foreach (int num in array2)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				text += ",";
			}
			text += num.ToString(CultureInfo.InvariantCulture);
		}
		sb.Append("<li>");
		sb.Append(text);
		sb.Append("</li>");
		sb.Append("<li>");
		sb.Append(term.Name);
		sb.Append("</li>");
		sb.Append("<li>");
		if (term.ChildTermIdList.Count > 0)
		{
			sb.Append(term.Id.ToString());
		}
		sb.Append("</li>");
		sb.Append("<li>");
		sb.Append((tickAll || filteredId == term.Id) ? "1" : string.Empty);
		sb.Append("</li>");
		sb.Append("<li>");
		sb.Append(term.Id.ToString());
		sb.Append("</li>");
	}

	internal static Dictionary<string, bool> GetTermStoreSupportedLangs(SPSite site)
	{
		Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
		TaxonomySession taxonomySession;
		try
		{
			taxonomySession = new TaxonomySession(site);
		}
		catch (ArgumentException)
		{
			taxonomySession = null;
		}
		catch (SPException)
		{
			taxonomySession = null;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1647406967u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "There was an error fetching the term store.  Error was {0}", ex3.Message);
			taxonomySession = null;
		}
		if (taxonomySession != null)
		{
			foreach (TermStore termStore in taxonomySession.TermStores)
			{
				foreach (int language in termStore.Languages)
				{
					string key = language.ToString(CultureInfo.InvariantCulture);
					if (!dictionary.ContainsKey(key))
					{
						dictionary.Add(key, value: false);
					}
				}
			}
		}
		return dictionary;
	}

	private static bool IsListPublishingCatalog(SPList spList)
	{
		SPFolder rootFolder = spList.RootFolder;
		if (rootFolder.Properties.ContainsKey("IsPublishingCatalog"))
		{
			string text = (string)rootFolder.GetProperty((object)"IsPublishingCatalog");
			if (text.Equals("true", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	private static void ProcessCatalogList(SPList list, List<int> currentBatchOfIds, ref Dictionary<int, bool> alreadyUpdatedItems)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (currentBatchOfIds == null || currentBatchOfIds.Count == 0)
		{
			ULS.SendTraceTag(1410396u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "No hidden list Ids to update for list {0} in web {1}.  Skipping catalog processing", list.Title, list.ParentWebUrl);
		}
		SPQuery val = new SPQuery();
		StringBuilder stringBuilder = new StringBuilder("<View Scope=\"RecursiveAll\"><Query><Where><In>");
		stringBuilder.Append("<FieldRef ID='{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}' LookupId='True'/><Values>");
		foreach (int currentBatchOfId in currentBatchOfIds)
		{
			stringBuilder.Append("<Value type='Lookup'>");
			stringBuilder.Append(currentBatchOfId.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append("</Value>");
		}
		stringBuilder.Append("</Values></In></Where></Query></View>");
		val.Query = stringBuilder.ToString();
		ULS.SendTraceTag(1410397u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Running item fetch query on catalog to find items to update for list {0} on web {1}.  Query text is {2}", list.Title, list.ParentWebUrl, val.Query);
		Dictionary<int, bool> localAlreadyUpdatedItems = alreadyUpdatedItems;
		List<int> itemIdsToAdd = new List<int>();
		ContentIterator contentIterator = new ContentIterator();
		contentIterator.ProcessListItems(list, val, delegate(SPListItem listItem)
		{
			if (!localAlreadyUpdatedItems.ContainsKey(((SPItem)listItem).ID))
			{
				itemIdsToAdd.Add(((SPItem)listItem).ID);
				ULS.SendTraceTag(1410398u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "System Updating list item id {0}.", ((SPItem)listItem).ID);
				listItem.SystemUpdate();
			}
		}, delegate(SPListItem listItem, Exception err)
		{
			ULS.SendExceptionTag(1410399u, ULSCat.msoulscat_OSRV_Taxonomy, err, "Error updating listItem {0} in list {1} in web {2} during ProcessCatalogList.", ((SPItem)listItem).ID, list.Title, list.ParentWebUrl);
			return false;
		});
		foreach (int item in itemIdsToAdd)
		{
			alreadyUpdatedItems[item] = true;
		}
	}

	private static void UpdateCatalogList(SPList list, List<int> listItemIdsForCatalogPush)
	{
		if (!list.Fields.Contains(new Guid("{F3B0ADF9-C1A2-4b02-920D-943FBA4B3611}")))
		{
			ULS.SendTraceTag(1410400u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Couldn't find taxonomy catch all column in list {0} in web {1}.  Skipping catalog update", list.Title, list.ParentWebUrl);
			return;
		}
		Dictionary<int, bool> alreadyUpdatedItems = new Dictionary<int, bool>();
		List<int> list2 = new List<int>();
		foreach (int item in listItemIdsForCatalogPush)
		{
			list2.Add(item);
			if (list2.Count > 50)
			{
				ULS.SendTraceTag(1410401u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.VerboseEx, "Batching catalog updates.");
				ProcessCatalogList(list, list2, ref alreadyUpdatedItems);
				list2.Clear();
			}
		}
		ULS.SendTraceTag(1410402u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.VerboseEx, "Processing remaining catalog updates.");
		if (list2.Count > 0)
		{
			ProcessCatalogList(list, list2, ref alreadyUpdatedItems);
		}
	}

	internal static void UpdateCatalogListItems(SPSite site, List<int> listItemIdsForCatalogPush)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		ULS.SendTraceTag(1410403u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "Updating Catalog List Items.");
		if (site == null || listItemIdsForCatalogPush.Count <= 0)
		{
			return;
		}
		if (site.Features[catalogPublishingFeatureId] != null)
		{
			SPList list = null;
			if (TryGetHiddenList(site, out list))
			{
				ULS.SendTraceTag(1410432u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.VerboseEx, "Iterating over each web in site for catalog push.");
				foreach (SPWeb item in (SPBaseCollection)site.AllWebs)
				{
					SPWeb val = item;
					SPWeb val2 = val;
					try
					{
						ULS.SendTraceTag(1410433u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.VerboseEx, "Iterating over each list in web to find catalog.");
						foreach (SPList item2 in (SPBaseCollection)val.Lists)
						{
							SPList val3 = item2;
							try
							{
								if (IsListPublishingCatalog(val3))
								{
									ULS.SendTraceTag(1410434u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Medium, "Pushing taxonomy hierachy changes into catalog {0} in web {1}.", val3.Title, val.Url);
									UpdateCatalogList(val3, listItemIdsForCatalogPush);
								}
								else
								{
									ULS.SendTraceTag(1410435u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.VerboseEx, "List {0} in web {1} is not a catalog.", val3.Title, val.Url);
								}
							}
							catch (Exception ex)
							{
								ULS.SendExceptionTag(1410436u, ULSCat.msoulscat_OSRV_Taxonomy, ex, "Exception iterating over lists in UpdateCatalogListItems.");
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendExceptionTag(1410437u, ULSCat.msoulscat_OSRV_Taxonomy, ex2, "Exception iterating over lists / webs in UpdateCatalogListItems.");
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			else
			{
				ULS.SendTraceTag(1410438u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Unexpected, "Can't find taxonomy hidden list in site {0} in UpdateCatalogListItems.", site.Url);
			}
		}
		ULS.SendTraceTag(1410439u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.VerboseEx, "Catalog feature not enabled on site collection, skipping catalog update.");
	}
}
