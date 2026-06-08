using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Xml;
using System.Xml.XPath;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SharedService;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class DataAdapterBdcSubmit : DataAdapter
{
	private string _name;

	private bool _submitAllowed;

	private string _lobSystemInstanceStr = string.Empty;

	private string _specificFinderStr = string.Empty;

	private string _entityNamespaceStr = string.Empty;

	private string _entityNameStr = string.Empty;

	private IMetadataCatalog _metadataCatalog;

	public override DataAdapterKind Kind => DataAdapterKind.Submit;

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
					throw new DataAdapterException(this, DataAdapterExceptionType.UseSubmitErrorMessage, ex, InfoPathResourceManager.Ids.DataAdapterBdcSubmitFailed, ex.Message);
				}
			}
			return _metadataCatalog;
		}
	}

	internal DataAdapterBdcSubmit()
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831942006u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "SolutionLifetime.DataAdapterBdcSubmit::DataAdapterBdcSubmit()");
		}
	}

	internal DataAdapterBdcSubmit(Solution solution)
		: this()
	{
		_solution = solution;
	}

	internal DataAdapterBdcSubmit(Solution solution, EnhancedBinaryReader reader)
		: this(solution)
	{
		Deserialize(reader);
	}

	internal override Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapter CreateSessionAdapter(Document document)
	{
		return new Microsoft.Office.InfoPath.Server.DocumentLifetime.DataAdapterBdcSubmit(this, document);
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteStringOrNull(_name);
		writer.Write(_submitAllowed);
		writer.WriteStringOrNull(_lobSystemInstanceStr);
		writer.WriteStringOrNull(_specificFinderStr);
		writer.WriteStringOrNull(_entityNamespaceStr);
		writer.WriteStringOrNull(_entityNameStr);
	}

	internal override void Deserialize(EnhancedBinaryReader reader)
	{
		_name = reader.ReadStringOrNull();
		_submitAllowed = reader.ReadBoolean();
		_lobSystemInstanceStr = reader.ReadStringOrNull();
		_specificFinderStr = reader.ReadStringOrNull();
		_entityNamespaceStr = reader.ReadStringOrNull();
		_entityNameStr = reader.ReadStringOrNull();
	}

	internal override void Parse(XPathNavigator dataAdapterNode, XPathNavigator serverConfigNode, XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831942007u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "SolutionLifetime.DataAdapterBdcSubmit::Parse()");
		}
		_solution = solution;
		_name = dataAdapterNode.GetAttribute("submitAdapterName", string.Empty);
		_lobSystemInstanceStr = dataAdapterNode.GetAttribute("lobSystemInstance", string.Empty);
		_specificFinderStr = dataAdapterNode.GetAttribute("specificFinder", string.Empty);
		_entityNamespaceStr = dataAdapterNode.GetAttribute("entityNamespace", string.Empty);
		_entityNameStr = dataAdapterNode.GetAttribute("entityName", string.Empty);
		_submitAllowed = dataAdapterNode.GetAttribute("submitAllowed", string.Empty).Equals("yes", StringComparison.OrdinalIgnoreCase);
	}

	internal void Execute(XPathNavigator queryFields, XPathNavigator resultFields, Document document, out long auxDomSize)
	{
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected O, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected O, but got Unknown
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Expected O, but got Unknown
		XPathNavigator xPathNavigator = null;
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		string empty4 = string.Empty;
		string empty5 = string.Empty;
		string s = string.Empty;
		if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1831942008u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "SolutionLifetime.DataAdapterBdcSubmit::Execute()");
		}
		if (!_submitAllowed)
		{
			DataAdapterException ex = new DataAdapterException(this, DataAdapterExceptionType.Internal, null, InfoPathResourceManager.Ids.DataAdapterSubmitNotAllowed);
			throw ex;
		}
		XPathNavigator xPathNavigator2 = queryFields.SelectSingleNode("./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'EIR']");
		empty = xPathNavigator2.Value;
		xPathNavigator2 = queryFields.SelectSingleNode("./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'lobSystemInstance']");
		empty3 = xPathNavigator2.Value;
		xPathNavigator2 = queryFields.SelectSingleNode("./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'entityInstanceHash']");
		empty4 = xPathNavigator2.Value;
		xPathNavigator = resultFields.Clone();
		xPathNavigator.MoveToFollowing(XPathNodeType.Element);
		if (string.IsNullOrEmpty(empty))
		{
			string empty6 = string.Empty;
			if (!string.IsNullOrEmpty(_lobSystemInstanceStr))
			{
				empty6 = _lobSystemInstanceStr;
			}
			else if (!string.IsNullOrEmpty(empty3))
			{
				empty6 = empty3;
			}
			else
			{
				IEntity entity = MetadataCatalog.GetEntity(_entityNamespaceStr, _entityNameStr);
				empty6 = ((IMetadataStruct)((IReadOnlyCollection<KeyValuePair<string, ILobSystemInstance>>)(object)((IDataClass)entity).GetLobSystem().GetLobSystemInstances())[0].Value).Name;
			}
			Type type = Type.GetType("Microsoft.Office.SharePoint.ClientExtensions.XmlAdapter, Microsoft.Office.SharePoint.ClientExtensions, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", throwOnError: false, ignoreCase: false);
			PropertyInfo property = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.GetProperty);
			object value = property.GetValue(null, null);
			object[] array = new object[7] { xPathNavigator.OuterXml, _entityNamespaceStr, _entityNameStr, _specificFinderStr, empty6, empty2, empty5 };
			try
			{
				s = (string)type.InvokeMember("ProcessXmlForCreateWithFields", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, value, array, CultureInfo.InvariantCulture);
			}
			catch (TargetInvocationException ex2)
			{
				if (ex2.InnerException == null || !DataAdapterBdcUtil.ShouldWrapExecuteException(ex2.InnerException))
				{
					throw;
				}
				if (!(ex2.InnerException is AuthenticationException))
				{
					throw new DataAdapterException(this, DataAdapterExceptionType.UseSubmitErrorMessage, ex2.InnerException, InfoPathResourceManager.Ids.DataAdapterBdcSubmitFailed, ex2.InnerException.Message);
				}
				DataAdapterBdcUtil.HandleAuthenticationException((AuthenticationException)ex2.InnerException, this);
			}
			empty2 = (string)array[5];
			empty5 = (string)array[6];
		}
		else
		{
			EntityInstanceReference val = null;
			IEntityInstance val2 = null;
			val = EntityInstanceReference.Deserialize(empty, MetadataCatalog);
			val2 = val.Materialize();
			HashCode obj = ((IFieldValueDictionary)val2).CalculateHashCode();
			HashCode val3 = new HashCode(empty4);
			if (!((object)val3).Equals((object)obj))
			{
				DataAdapterException ex3 = new DataAdapterException(this, DataAdapterExceptionType.UserReadable, null, InfoPathResourceManager.Ids.DataAdapterBdcHashCodeMismatched);
				throw ex3;
			}
			Type type2 = Type.GetType("Microsoft.Office.SharePoint.ClientExtensions.XmlAdapter, Microsoft.Office.SharePoint.ClientExtensions, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c", throwOnError: false, ignoreCase: false);
			PropertyInfo property2 = type2.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.GetProperty);
			object value2 = property2.GetValue(null, null);
			object[] array2 = new object[4] { xPathNavigator.OuterXml, empty, empty2, empty5 };
			try
			{
				s = (string)type2.InvokeMember("ProcessXmlForUpdate", BindingFlags.Instance | BindingFlags.Public | BindingFlags.InvokeMethod, null, value2, array2, CultureInfo.InvariantCulture);
			}
			catch (TargetInvocationException ex4)
			{
				if (ex4.InnerException == null || !DataAdapterBdcUtil.ShouldWrapExecuteException(ex4.InnerException))
				{
					throw;
				}
				if (!(ex4.InnerException is AuthenticationException))
				{
					throw new DataAdapterException(this, DataAdapterExceptionType.UseSubmitErrorMessage, ex4.InnerException, InfoPathResourceManager.Ids.DataAdapterBdcSubmitFailed, ex4.InnerException.Message);
				}
				DataAdapterBdcUtil.HandleAuthenticationException((AuthenticationException)ex4.InnerException, this);
			}
			empty2 = (string)array2[2];
			empty5 = (string)array2[3];
		}
		xPathNavigator2 = queryFields.SelectSingleNode("./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'entityInstanceHash']");
		xPathNavigator2.SetValue(empty5);
		xPathNavigator2 = queryFields.SelectSingleNode("./*[local-name(.) = 'entityInstance']/*[local-name(.) = 'EIR']");
		xPathNavigator2.SetValue(empty2);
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
}
