using System;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class DataAdapterEmail : DataAdapter, IBinarySerializable
{
	private const int SerializationVersion = 1;

	private Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterEmail _solnDataAdapter;

	private string _name;

	private XPathTypedValueHost[] _fields = new XPathTypedValueHost[5];

	private string _intro;

	private EmailAttachmentType _emailAttachmentType;

	internal override string Name => _name;

	internal override Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapter SolutionAdapter => _solnDataAdapter;

	internal XPathTypedValue To
	{
		get
		{
			if (_fields[0] == null)
			{
				_fields[0] = new XPathTypedValueHost(base.Document, this, _solnDataAdapter.To.Value, _solnDataAdapter.To.ValueType, allowEmptyLiteral: true, allowEmptyXPathResult: true);
			}
			return (XPathTypedValue)(object)_fields[0];
		}
	}

	internal XPathTypedValue CC
	{
		get
		{
			if (_fields[1] == null)
			{
				_fields[1] = new XPathTypedValueHost(base.Document, this, _solnDataAdapter.CC.Value, _solnDataAdapter.CC.ValueType, allowEmptyLiteral: true, allowEmptyXPathResult: true);
			}
			return (XPathTypedValue)(object)_fields[1];
		}
	}

	internal XPathTypedValue Bcc
	{
		get
		{
			if (_fields[2] == null)
			{
				_fields[2] = new XPathTypedValueHost(base.Document, this, _solnDataAdapter.Bcc.Value, _solnDataAdapter.Bcc.ValueType, allowEmptyLiteral: true, allowEmptyXPathResult: true);
			}
			return (XPathTypedValue)(object)_fields[2];
		}
	}

	internal XPathTypedValue Subject
	{
		get
		{
			if (_fields[3] == null)
			{
				_fields[3] = new XPathTypedValueHost(base.Document, this, _solnDataAdapter.Subject.Value, _solnDataAdapter.Subject.ValueType, allowEmptyLiteral: true, allowEmptyXPathResult: true);
			}
			return (XPathTypedValue)(object)_fields[3];
		}
	}

	internal string Intro
	{
		get
		{
			if (_intro == null)
			{
				return _solnDataAdapter.Intro;
			}
			return _intro;
		}
		set
		{
			if (value == null)
			{
				_intro = string.Empty;
			}
			else
			{
				_intro = value;
			}
		}
	}

	internal XPathTypedValue AttachmentFileName
	{
		get
		{
			if (_fields[4] == null)
			{
				_fields[4] = new XPathTypedValueHost(base.Document, this, _solnDataAdapter.AttachmentFileName.Value, _solnDataAdapter.AttachmentFileName.ValueType, allowEmptyLiteral: false, allowEmptyXPathResult: false);
			}
			return (XPathTypedValue)(object)_fields[4];
		}
	}

	internal EmailAttachmentType EmailAttachmentType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _emailAttachmentType;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Invalid comparison between Unknown and I4
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			_emailAttachmentType = value;
			if ((int)_emailAttachmentType == 0)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOLKSERVERMAILHTML_OMSET);
				return;
			}
			if ((int)_emailAttachmentType == 2)
			{
				InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOLKSERVERMAILXMLXSN_OMSET);
				return;
			}
			_emailAttachmentType = (EmailAttachmentType)1;
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSOLKSERVERMAILXML_OMSET);
		}
	}

	internal override AdapterType Type => AdapterType.Email;

	internal DataAdapterEmail(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterEmail solnDataAdapter, Document document)
		: base(document)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		_solnDataAdapter = solnDataAdapter;
		_name = solnDataAdapter.Name;
		_emailAttachmentType = solnDataAdapter.EmailAttachmentType;
	}

	internal DataAdapterEmail(EnhancedBinaryReader reader)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (reader.VersionTable[VersionTableEntryId.DataAdapterEmail] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.DataAdapterEmail);
		}
		_name = reader.ReadString();
		for (int i = 0; i < _fields.Length; i++)
		{
			if (reader.ReadBoolean())
			{
				_fields[i] = new XPathTypedValueHost(reader);
			}
		}
		_intro = reader.ReadStringOrNull();
		_emailAttachmentType = (EmailAttachmentType)reader.ReadInt32();
	}

	internal override void FinishDeserialization(Document document)
	{
		base.FinishDeserialization(document);
		_solnDataAdapter = (Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterEmail)_document.Solution.DataAdapters[Name];
		XPathTypedValueHost[] fields = _fields;
		for (int i = 0; i < fields.Length; i++)
		{
			fields[i]?.FinishDeserialization(base.Document, this);
		}
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected I4, but got Unknown
		writer.VersionTable[VersionTableEntryId.DataAdapterEmail] = 1;
		writer.Write(_name);
		for (int i = 0; i < _fields.Length; i++)
		{
			bool flag = _fields[i] != null;
			writer.Write(flag);
			if (flag)
			{
				_fields[i].Serialize(writer);
			}
		}
		writer.WriteStringOrNull(_intro);
		writer.Write((int)_emailAttachmentType);
	}

	private string GetDefaultFieldValue(Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterEmail.FieldOffsets offset, out bool xPathEmptyResult)
	{
		xPathEmptyResult = false;
		string value = string.Empty;
		string valueType = string.Empty;
		bool allowEmptyLiteral = true;
		bool allowEmptyXPathResult = true;
		switch (offset)
		{
		case Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterEmail.FieldOffsets.To:
			value = _solnDataAdapter.To.Value;
			valueType = _solnDataAdapter.To.ValueType;
			break;
		case Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterEmail.FieldOffsets.CC:
			value = _solnDataAdapter.CC.Value;
			valueType = _solnDataAdapter.CC.ValueType;
			break;
		case Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterEmail.FieldOffsets.Bcc:
			value = _solnDataAdapter.Bcc.Value;
			valueType = _solnDataAdapter.Bcc.ValueType;
			break;
		case Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterEmail.FieldOffsets.Subject:
			value = _solnDataAdapter.Subject.Value;
			valueType = _solnDataAdapter.Subject.ValueType;
			break;
		case Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterEmail.FieldOffsets.AttachmentFileName:
			value = _solnDataAdapter.AttachmentFileName.Value;
			valueType = _solnDataAdapter.AttachmentFileName.ValueType;
			allowEmptyLiteral = false;
			allowEmptyXPathResult = false;
			break;
		}
		return new XPathTypedValueHost(base.Document, this, value, valueType, allowEmptyLiteral, allowEmptyXPathResult).EvaluateInternal(out xPathEmptyResult);
	}

	private void ExecuteInternal(XPathNavigator input)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		XPathNavigator xPathNavigator = input;
		bool sendAsInfoMail = false;
		if (xPathNavigator == null)
		{
			xPathNavigator = _document.MainXml.CreateNavigator();
			sendAsInfoMail = true;
		}
		string[] array = new string[5];
		bool[] array2 = new bool[5];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = ((_fields[i] != null) ? _fields[i].EvaluateInternal(out array2[i]) : GetDefaultFieldValue((Microsoft.Office.InfoPath.Server.SolutionLifetime.DataAdapterEmail.FieldOffsets)i, out array2[i]));
		}
		if (array2[0] && array2[1] && array2[2])
		{
			throw new DataAdapterException(SolutionAdapter, DataAdapterExceptionType.UserReadable, null, InfoPathResourceManager.Ids.DataAdapterSharePointSubmitXpathNoMatch, (_fields[0] != null) ? ((XPathTypedValue)_fields[0]).XPath : _solnDataAdapter.To.Value);
		}
		string name = base.Document.CurrentView.Name;
		DatabaseHelper.CheckErrorBoard(_document, SolutionAdapter, input);
		string text = array[4];
		if (_fields[4] == null || !_fields[4].SetThroughOM)
		{
			if (string.IsNullOrEmpty(text))
			{
				text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.DataAdapterEmailXmlAttachmentDefaultName);
			}
			text = EnsureXmlExtension(text);
		}
		using RoundTripTimeMonitoredScope roundTripTimeMonitoredScope = new RoundTripTimeMonitoredScope(RoundTripType.DataConnection, Name);
		using (PerformanceAgent performanceAgent = new PerformanceAgent(PerformanceAgent.AgentType.DataAdapterSubmit, base.Document.Solution))
		{
			_solnDataAdapter.Execute(xPathNavigator, array[0], array[1], array[2], array[3], Intro, text, name, sendAsInfoMail, EmailAttachmentType, base.Document.Solution.XPathManager.CloneProcessorObject(), base.Document.HostInformation.AbsoluteSolutionLocation);
			performanceAgent.CompletedSuccesfully = true;
		}
		if (base.Document != null && base.Document.Solution != null)
		{
			roundTripTimeMonitoredScope.Solution = base.Document.Solution;
		}
	}

	internal override void Execute()
	{
		ExecuteInternal(null);
	}

	internal void Execute(XPathNavigator input)
	{
		ExecuteInternal(input);
	}

	internal static string EnsureXmlExtension(string input)
	{
		string result = input;
		if (!input.EndsWith(".xml", StringComparison.OrdinalIgnoreCase))
		{
			result = input + ".xml";
		}
		return result;
	}

	internal override bool NeedsSerialization()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		XPathTypedValueHost[] fields = _fields;
		foreach (XPathTypedValueHost xPathTypedValueHost in fields)
		{
			if (xPathTypedValueHost != null)
			{
				return true;
			}
		}
		if (EmailAttachmentType != _solnDataAdapter.EmailAttachmentType)
		{
			return true;
		}
		return !string.IsNullOrEmpty(_intro);
	}
}
