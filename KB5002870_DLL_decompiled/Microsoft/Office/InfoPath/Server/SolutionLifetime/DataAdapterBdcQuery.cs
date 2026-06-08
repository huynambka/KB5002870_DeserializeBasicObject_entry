using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.XPath;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterBdcQuery : DataAdapter, IListItemDataProvider
{
	private string _name;

	private bool _queryAllowed;

	private Version _entitySchemaVersion;

	private string _lobSystemInstanceStr = string.Empty;

	private string _specificFinderStr = string.Empty;

	private string _entityNamespaceStr = string.Empty;

	private string _entityNameStr = string.Empty;

	private IMetadataCatalog _metadataCatalog;

	public override DataAdapterKind Kind => DataAdapterKind.Query;

	public override string Name => _name;

	internal string LobSystemInstance => _lobSystemInstanceStr;

	internal string SpecificFinder => _specificFinderStr;

	internal string EntityNamespace => _entityNamespaceStr;

	internal string EntityName => _entityNameStr;

	private IMetadataCatalog MetadataCatalog
	{
		get
		{
			if (_metadataCatalog == null)
			{
				try
				{
					BdcService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<BdcService>(string.Empty);
					if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
					{
						_metadataCatalog = (IMetadataCatalog)(object)value.GetDatabaseBackedMetadataCatalog(SPServiceContext.Current);
					}
				}
				catch (InvalidOperationException ex)
				{
					throw new DataAdapterException(this, DataAdapterExceptionType.Internal, ex, ex.Message);
				}
			}
			return _metadataCatalog;
		}
	}

	internal DataAdapterBdcQuery()
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831942001u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "SolutionLifetime.DataAdapterBdcQuery::DataAdapterBdcQuery()");
		}
	}

	internal DataAdapterBdcQuery(Solution solution)
		: this()
	{
		_solution = solution;
	}

	internal DataAdapterBdcQuery(Solution solution, EnhancedBinaryReader reader)
		: this(solution)
	{
		Deserialize(reader);
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterBdcQuery(this, document);
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteStringOrNull(_name);
		writer.Write(_queryAllowed);
		writer.WriteStringOrNull(_lobSystemInstanceStr);
		writer.WriteStringOrNull(_specificFinderStr);
		writer.WriteStringOrNull(_entityNamespaceStr);
		writer.WriteStringOrNull(_entityNameStr);
		writer.Write(_entitySchemaVersion.ToString());
	}

	internal override void Deserialize(EnhancedBinaryReader reader)
	{
		_name = reader.ReadStringOrNull();
		_queryAllowed = reader.ReadBoolean();
		_lobSystemInstanceStr = reader.ReadStringOrNull();
		_specificFinderStr = reader.ReadStringOrNull();
		_entityNamespaceStr = reader.ReadStringOrNull();
		_entityNameStr = reader.ReadStringOrNull();
		_entitySchemaVersion = new Version(reader.ReadString());
	}

	internal override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831942004u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "SolutionLifetime.DataAdapterBdcQuery::Parse()");
		}
		_solution = solution;
		_name = dataAdapterNode.GetAttribute("name", string.Empty);
		_lobSystemInstanceStr = dataAdapterNode.GetAttribute("lobSystemInstance", string.Empty);
		_specificFinderStr = dataAdapterNode.GetAttribute("specificFinder", string.Empty);
		_entityNamespaceStr = dataAdapterNode.GetAttribute("entityNamespace", string.Empty);
		_entityNameStr = dataAdapterNode.GetAttribute("entityName", string.Empty);
		_queryAllowed = dataAdapterNode.GetAttribute("queryAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
		_entitySchemaVersion = new Version(dataAdapterNode.GetAttribute("entitySchemaVersion", string.Empty));
	}

	internal void Execute(XPathNavigator queryFields, XPathNavigator resultFields, Identity bdcIdentity, Document document, out long auxDomSize)
	{
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831942005u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "SolutionLifetime.DataAdapterBdcQuery::Execute()");
		}
		if (!_queryAllowed)
		{
			DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterQueryNotAllowed);
			throw ex;
		}
		IEntity entity = MetadataCatalog.GetEntity(_entityNamespaceStr, _entityNameStr);
		if (((IDataClass)entity).Version.Major != _entitySchemaVersion.Major || ((IDataClass)entity).Version.Minor != _entitySchemaVersion.Minor)
		{
			throw new InfoPathFailureNoRetryException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterBdcEntitySchemaVersionMismatched));
		}
		EntityInstanceReference val = null;
		if (bdcIdentity != null)
		{
			val = new EntityInstanceReference(entity.FindSpecific(bdcIdentity, _specificFinderStr, ((IReadOnlyDictionary<string, ILobSystemInstance>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances())[_lobSystemInstanceStr], false));
		}
		else
		{
			XPathNavigator xPathNavigator = queryFields.SelectSingleNode("./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'EIR']");
			string text = xPathNavigator.ToString();
			if (!string.IsNullOrEmpty(text))
			{
				val = EntityInstanceReference.Deserialize(text, MetadataCatalog);
			}
		}
		if (val == null)
		{
			DataAdapterException ex2 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterBdcEirMissing);
			throw ex2;
		}
		bool flag = false;
		IRuntimeHelper helper = MetadataCatalog.Helper;
		if (!string.IsNullOrEmpty(_lobSystemInstanceStr))
		{
			flag = helper.VerifyEntityInstanceReference(val, _lobSystemInstanceStr);
		}
		if (!flag)
		{
			DataAdapterException ex3 = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterBdcLsiMismatched);
			throw ex3;
		}
		XPathNavigator xPathNavigator2 = null;
		string s = string.Empty;
		string empty = string.Empty;
		string empty2 = string.Empty;
		xPathNavigator2 = resultFields.Clone();
		xPathNavigator2.MoveToFollowing(XPathNodeType.Element);
		Type type = Type.GetType("Microsoft.Office.SharePoint.ClientExtensions.XmlAdapter, Microsoft.Office.SharePoint.ClientExtensions, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", throwOnError: false, ignoreCase: false);
		PropertyInfo property = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.GetProperty);
		object value = property.GetValue(null, null);
		object[] array = new object[4]
		{
			xPathNavigator2.OuterXml,
			val.Serialize(),
			empty,
			empty2
		};
		try
		{
			s = (string)type.InvokeMember("ProcessXmlForRead", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, value, array, CultureInfo.InvariantCulture);
		}
		catch (TargetInvocationException ex4)
		{
			if (ex4.InnerException == null || !DataAdapterBdcUtil.ShouldWrapExecuteException(ex4.InnerException))
			{
				throw;
			}
			if (!(ex4.InnerException is AuthenticationException))
			{
				throw new DataAdapterException(this, DataAdapterExceptionType.Internal, ex4.InnerException, ex4.InnerException.Message);
			}
			DataAdapterBdcUtil.HandleAuthenticationException((AuthenticationException)ex4.InnerException, this);
		}
		empty = (string)array[2];
		empty2 = (string)array[3];
		XPathNavigator xPathNavigator3 = queryFields.SelectSingleNode("./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'entityInstanceHash']");
		xPathNavigator3.SetValue(empty2);
		xPathNavigator3 = queryFields.SelectSingleNode("./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'EIR']");
		xPathNavigator3.SetValue(empty);
		XmlDocument xmlDocument = new XmlDocument();
		using (StringReader input = new StringReader(s))
		{
			XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XPathNavigator parentOfNewChildren = xmlDocument.CreateNavigator();
		WebServiceHelper.ReplaceChildren(parentOfNewChildren, resultFields, document);
		auxDomSize = resultFields.OuterXml.Length;
	}

	string IListItemDataProvider.GetListItemQueryParameterString(Document document)
	{
		return string.Empty;
	}

	string IListItemDataProvider.UrlEncodedListId(Document document)
	{
		return string.Empty;
	}

	SPContext IListItemDataProvider.GetCurrentListItemContext(Document document)
	{
		return null;
	}
}
