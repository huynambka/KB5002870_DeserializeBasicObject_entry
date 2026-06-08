using System.Collections;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class RowParametersInTransform : Control, ITransformer, IConnector, IRowConsumer, IParametersInProvider
{
	internal class RowParamsMatch
	{
		public string ParameterName = string.Empty;

		public string RowFieldName = string.Empty;

		public int FieldIndex = -1;

		public int ParamIndex = -1;

		public RowParamsMatch(string rowFieldName, string paramName)
		{
			ParameterName = paramName;
			RowFieldName = rowFieldName;
		}
	}

	private const string _providerInterfaceName = "ParamsIn_TQ_";

	private const string _consumerInterfaceName = "Row_TQ_";

	private InterfaceProperties _paramsInInterface;

	private InterfaceProperties _rowInterface;

	private ConnectionRunAt _runAt;

	private ArrayList _matches;

	private int _numParams;

	private int _qualifier;

	public string ProviderInterfaceName => "ParamsIn_TQ_";

	public string ConsumerInterfaceName => "Row_TQ_";

	public InterfaceProperties ParametersInInterface
	{
		get
		{
			if (_paramsInInterface == null)
			{
				_paramsInInterface = new InterfaceProperties(ProviderInterfaceName, "IParametersInProvider", 1, ConnectionRunAt.ServerAndClient, this, ProviderInterfaceName, string.Empty, string.Empty);
			}
			return _paramsInInterface;
		}
	}

	public InterfaceProperties RowInterface
	{
		get
		{
			if (_rowInterface == null)
			{
				_rowInterface = new InterfaceProperties(ConsumerInterfaceName, "IRowConsumer", 1, ConnectionRunAt.ServerAndClient, this, ConsumerInterfaceName, string.Empty, string.Empty);
			}
			return _rowInterface;
		}
	}

	public ConnectionRunAt RunAt
	{
		get
		{
			return _runAt;
		}
		set
		{
			_runAt = value;
		}
	}

	public int Qualifier
	{
		get
		{
			return _qualifier;
		}
		set
		{
			_qualifier = value;
		}
	}

	public event ParametersInReadyEventHandler ParametersInReady;

	public event NoParametersInEventHandler NoParametersIn;

	public RowParametersInTransform(string xformInfo)
	{
		string text = xformInfo.Replace("(", string.Empty);
		string[] array = text.Split(')');
		if (array.Length <= 0)
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationBadXformPersistence"));
		}
		_matches = new ArrayList();
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2 != string.Empty)
			{
				string[] array3 = text2.Split('=');
				if (array3.Length != 2)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationBadXformPersistence"));
				}
				_matches.Add(new RowParamsMatch(Connection.Decode(array3[0], ConnectionEncoding.XFormEncode), Connection.Decode(array3[1], ConnectionEncoding.XFormEncode)));
			}
		}
		if (_matches.Count == 0)
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationBadXformPersistence"));
		}
	}

	public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
	{
		switch (interfaceName)
		{
		case "ParamsIn_TQ_":
			return ParametersInInterface;
		case "Row_TQ_":
			return RowInterface;
		default:
			ULS.ShipAssertTag(943285618u, ULSCat.msoulscat_WSS_WebParts, false, "{0} Invalid Transformer Interface Name", interfaceName);
			return null;
		}
	}

	public void RowProviderInit(object sender, RowProviderInitEventArgs rowProviderInitEventArgs)
	{
		if (rowProviderInitEventArgs.FieldList != null)
		{
			int num = 0;
			string[] fieldList = rowProviderInitEventArgs.FieldList;
			foreach (string text in fieldList)
			{
				foreach (RowParamsMatch match in _matches)
				{
					if (match.RowFieldName == text)
					{
						match.FieldIndex = num;
					}
				}
				num++;
			}
			{
				foreach (RowParamsMatch match2 in _matches)
				{
					if (match2.FieldIndex == -1)
					{
						throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
					}
				}
				return;
			}
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
	}

	public void ParametersInConsumerInit(object sender, ParametersInConsumerInitEventArgs parametersInConsumerInitEventArgs)
	{
		if (parametersInConsumerInitEventArgs.ParameterInProperties != null)
		{
			int num = 0;
			ParameterInProperty[] parameterInProperties = parametersInConsumerInitEventArgs.ParameterInProperties;
			foreach (ParameterInProperty parameterInProperty in parameterInProperties)
			{
				bool flag = false;
				foreach (RowParamsMatch match in _matches)
				{
					if (match.ParameterName == parameterInProperty.ParameterName)
					{
						match.ParamIndex = num;
						flag = true;
					}
				}
				num++;
				if (parameterInProperty.Required && !flag)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
				}
			}
			foreach (RowParamsMatch match2 in _matches)
			{
				if (match2.ParamIndex == -1)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
				}
			}
			_numParams = parametersInConsumerInitEventArgs.ParameterInProperties.Length;
			return;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
	}

	public void RowReady(object sender, RowReadyEventArgs rowReadyEventArgs)
	{
		ParametersInReadyEventArgs e = new ParametersInReadyEventArgs();
		e.ParameterValues = new string[_numParams];
		if (string.Compare(rowReadyEventArgs.SelectionStatus, "Standard", ignoreCase: false, CultureInfo.InvariantCulture) == 0 || string.Compare(rowReadyEventArgs.SelectionStatus, "New", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
		{
			for (int i = 0; i < _numParams; i++)
			{
				bool flag = false;
				if (rowReadyEventArgs.Rows != null && rowReadyEventArgs.Rows[0] != null)
				{
					foreach (RowParamsMatch match in _matches)
					{
						if (match.ParamIndex != i)
						{
							continue;
						}
						if (match.FieldIndex >= 0)
						{
							if (rowReadyEventArgs.Rows[0][match.FieldIndex] != null)
							{
								e.ParameterValues[i] = Utility.PossibleDateToString(rowReadyEventArgs.Rows[0][match.FieldIndex]);
							}
							else
							{
								e.ParameterValues[i] = string.Empty;
							}
							flag = true;
							break;
						}
						throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
					}
				}
				if (!flag)
				{
					e.ParameterValues[i] = string.Empty;
				}
			}
			this.ParametersInReady(this, e);
		}
		else
		{
			if (string.Compare(rowReadyEventArgs.SelectionStatus, "None", ignoreCase: false, CultureInfo.InvariantCulture) != 0)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
			}
			this.NoParametersIn(this, null);
		}
	}

	public ConnectionRunAt CanRunAt()
	{
		return ConnectionRunAt.ServerAndClient;
	}

	public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
	{
	}

	public void PartCommunicationInit()
	{
		ULS.ShipAssertTag(943285625u, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!");
	}

	public void PartCommunicationMain()
	{
		ULS.ShipAssertTag(943285626u, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!");
	}

	public string GetTransformName()
	{
		return "RowParamsInXform";
	}

	public string GetClientSideRegisterScript()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		foreach (RowParamsMatch match in _matches)
		{
			if (text != string.Empty && text2 != string.Empty)
			{
				text += ",";
				text2 += ",";
			}
			text = text + "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(match.RowFieldName) + "\"";
			text2 = text2 + "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(match.ParameterName) + "\"";
		}
		return "var fieldNames_TQ_ = new Array(" + text + ");\nvar paramNames_TQ_ = new Array(" + text2 + ");\nvar Row_TQ_ = new Row2ParamsIn_GetRow(\"ParamsIn_TQ_\", fieldNames_TQ_, paramNames_TQ_);var ParamsIn_TQ_ = Row_TQ_;";
	}
}
