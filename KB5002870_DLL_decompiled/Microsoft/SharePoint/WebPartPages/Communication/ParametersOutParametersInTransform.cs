using System;
using System.Collections;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class ParametersOutParametersInTransform : Control, ITransformer, IConnector, IParametersOutConsumer, IParametersInProvider
{
	internal class ParamsMatch
	{
		public string ParamOutName = string.Empty;

		public string ParamInName = string.Empty;

		public int ParamOutIndex = -1;

		public int ParamInIndex = -1;

		public ParamsMatch(string paramInName, string paramOutName)
		{
			ParamInName = paramInName;
			ParamOutName = paramOutName;
		}
	}

	private const string _providerInterfaceName = "ParamsIn_TQ_";

	private const string _consumerInterfaceName = "ParamsOut_TQ_";

	private InterfaceProperties _paramsInInterface;

	private InterfaceProperties _paramsOutInterface;

	private ConnectionRunAt _runAt;

	private ArrayList _matches;

	private int _numParams;

	private int _qualifier;

	public string ProviderInterfaceName => "ParamsIn_TQ_";

	public string ConsumerInterfaceName => "ParamsOut_TQ_";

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

	public InterfaceProperties ParametersOutInterface
	{
		get
		{
			if (_paramsOutInterface == null)
			{
				_paramsOutInterface = new InterfaceProperties(ConsumerInterfaceName, "IParametersOutConsumer", 1, ConnectionRunAt.ServerAndClient, this, ConsumerInterfaceName, string.Empty, string.Empty);
			}
			return _paramsOutInterface;
		}
	}

	public ConnectionRunAt RunAt
	{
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

	public ParametersOutParametersInTransform(string xformInfo)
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
				_matches.Add(new ParamsMatch(Connection.Decode(array3[1], ConnectionEncoding.XFormEncode), Connection.Decode(array3[0], ConnectionEncoding.XFormEncode)));
			}
		}
		if (_matches.Count == 0)
		{
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationBadXformPersistence"));
		}
	}

	public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
	{
		return interfaceName switch
		{
			"ParamsIn_TQ_" => ParametersInInterface, 
			"ParamsOut_TQ_" => ParametersOutInterface, 
			_ => null, 
		};
	}

	public void ParametersOutProviderInit(object sender, ParametersOutProviderInitEventArgs parametersOutProviderInitEventArgs)
	{
		if (parametersOutProviderInitEventArgs.ParameterOutProperties != null)
		{
			int num = 0;
			ParameterOutProperty[] parameterOutProperties = parametersOutProviderInitEventArgs.ParameterOutProperties;
			foreach (ParameterOutProperty parameterOutProperty in parameterOutProperties)
			{
				foreach (ParamsMatch match in _matches)
				{
					if (match.ParamOutName == parameterOutProperty.ParameterName)
					{
						match.ParamOutIndex = num;
					}
				}
				num++;
			}
			{
				foreach (ParamsMatch match2 in _matches)
				{
					if (match2.ParamOutIndex == -1)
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
				foreach (ParamsMatch match in _matches)
				{
					if (match.ParamInName == parameterInProperty.ParameterName)
					{
						match.ParamInIndex = num;
						flag = true;
					}
				}
				num++;
				if (parameterInProperty.Required && !flag)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
				}
			}
			foreach (ParamsMatch match2 in _matches)
			{
				if (match2.ParamInIndex == -1)
				{
					throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
				}
			}
			_numParams = parametersInConsumerInitEventArgs.ParameterInProperties.Length;
			return;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
	}

	public void ParametersOutReady(object sender, ParametersOutReadyEventArgs parametersOutReadyEventArgs)
	{
		ParametersInReadyEventArgs e = new ParametersInReadyEventArgs();
		e.ParameterValues = new string[_numParams];
		if (parametersOutReadyEventArgs.ParameterValues != null)
		{
			for (int i = 0; i < _numParams; i++)
			{
				bool flag = false;
				foreach (ParamsMatch match in _matches)
				{
					if (match.ParamInIndex == i)
					{
						if (match.ParamOutIndex >= 0 && match.ParamOutIndex < parametersOutReadyEventArgs.ParameterValues.Length)
						{
							e.ParameterValues[i] = parametersOutReadyEventArgs.ParameterValues[match.ParamOutIndex];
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
			return;
		}
		throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
	}

	public void NoParametersOut(object sender, EventArgs e)
	{
		this.NoParametersIn(this, null);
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
		ULS.ShipAssertTag(943285304u, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!");
	}

	public void PartCommunicationMain()
	{
		ULS.ShipAssertTag(943285305u, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!");
	}

	public string GetTransformName()
	{
		return "ParametersOutParametersInTransform";
	}

	public string GetClientSideRegisterScript()
	{
		string text = string.Empty;
		string text2 = string.Empty;
		foreach (ParamsMatch match in _matches)
		{
			if (text != string.Empty && text2 != string.Empty)
			{
				text += ",";
				text2 += ",";
			}
			text = text + "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(match.ParamOutName) + "\"";
			text2 = text2 + "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(match.ParamInName) + "\"";
		}
		return "var paramOutNames_TQ_ = new Array(" + text + ");\nvar paramInNames_TQ_ = new Array(" + text2 + ");\nvar ParamsOut_TQ_ = new ParamsOut2In_GetParamsOut(\"ParamsIn_TQ_\", paramOutNames_TQ_, paramInNames_TQ_);var ParamsIn_TQ_ = ParamsOut_TQ_;";
	}
}
