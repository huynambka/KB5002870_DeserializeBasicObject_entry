using System;
using System.Collections;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002EA1 RID: 11937
	internal class ParametersOutParametersInTransform : Control, ITransformer, IConnector, IParametersOutConsumer, IParametersInProvider
	{
		// Token: 0x170095A1 RID: 38305
		// (get) Token: 0x0601CE08 RID: 118280 RVA: 0x009DCEC9 File Offset: 0x009DB0C9
		public string ProviderInterfaceName
		{
			get
			{
				return "ParamsIn_TQ_";
			}
		}

		// Token: 0x170095A2 RID: 38306
		// (get) Token: 0x0601CE09 RID: 118281 RVA: 0x009DCED0 File Offset: 0x009DB0D0
		public string ConsumerInterfaceName
		{
			get
			{
				return "ParamsOut_TQ_";
			}
		}

		// Token: 0x170095A3 RID: 38307
		// (get) Token: 0x0601CE0A RID: 118282 RVA: 0x009DCED8 File Offset: 0x009DB0D8
		public InterfaceProperties ParametersInInterface
		{
			get
			{
				if (this._paramsInInterface == null)
				{
					this._paramsInInterface = new InterfaceProperties(this.ProviderInterfaceName, "IParametersInProvider", 1, ConnectionRunAt.ServerAndClient, this, this.ProviderInterfaceName, string.Empty, string.Empty);
				}
				return this._paramsInInterface;
			}
		}

		// Token: 0x170095A4 RID: 38308
		// (get) Token: 0x0601CE0B RID: 118283 RVA: 0x009DCF1C File Offset: 0x009DB11C
		public InterfaceProperties ParametersOutInterface
		{
			get
			{
				if (this._paramsOutInterface == null)
				{
					this._paramsOutInterface = new InterfaceProperties(this.ConsumerInterfaceName, "IParametersOutConsumer", 1, ConnectionRunAt.ServerAndClient, this, this.ConsumerInterfaceName, string.Empty, string.Empty);
				}
				return this._paramsOutInterface;
			}
		}

		// Token: 0x170095A5 RID: 38309
		// (set) Token: 0x0601CE0C RID: 118284 RVA: 0x009DCF60 File Offset: 0x009DB160
		public ConnectionRunAt RunAt
		{
			set
			{
				this._runAt = value;
			}
		}

		// Token: 0x170095A6 RID: 38310
		// (get) Token: 0x0601CE0D RID: 118285 RVA: 0x009DCF69 File Offset: 0x009DB169
		// (set) Token: 0x0601CE0E RID: 118286 RVA: 0x009DCF71 File Offset: 0x009DB171
		public int Qualifier
		{
			get
			{
				return this._qualifier;
			}
			set
			{
				this._qualifier = value;
			}
		}

		// Token: 0x0601CE0F RID: 118287 RVA: 0x009DCF7C File Offset: 0x009DB17C
		public ParametersOutParametersInTransform(string xformInfo)
		{
			string text = xformInfo.Replace("(", string.Empty);
			string[] array = text.Split(new char[] { ')' });
			if (array.Length <= 0)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationBadXformPersistence"));
			}
			this._matches = new ArrayList();
			foreach (string text2 in array)
			{
				if (text2 != string.Empty)
				{
					string[] array3 = text2.Split(new char[] { '=' });
					if (array3.Length != 2)
					{
						throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationBadXformPersistence"));
					}
					this._matches.Add(new ParametersOutParametersInTransform.ParamsMatch(Connection.Decode(array3[1], ConnectionEncoding.XFormEncode), Connection.Decode(array3[0], ConnectionEncoding.XFormEncode)));
				}
			}
			if (this._matches.Count == 0)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationBadXformPersistence"));
			}
		}

		// Token: 0x140000C2 RID: 194
		// (add) Token: 0x0601CE10 RID: 118288 RVA: 0x009DD070 File Offset: 0x009DB270
		// (remove) Token: 0x0601CE11 RID: 118289 RVA: 0x009DD0A8 File Offset: 0x009DB2A8
		public event ParametersInReadyEventHandler ParametersInReady;

		// Token: 0x140000C3 RID: 195
		// (add) Token: 0x0601CE12 RID: 118290 RVA: 0x009DD0E0 File Offset: 0x009DB2E0
		// (remove) Token: 0x0601CE13 RID: 118291 RVA: 0x009DD118 File Offset: 0x009DB318
		public event NoParametersInEventHandler NoParametersIn;

		// Token: 0x0601CE14 RID: 118292 RVA: 0x009DD150 File Offset: 0x009DB350
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (interfaceName != null)
			{
				if (interfaceName == "ParamsIn_TQ_")
				{
					return this.ParametersInInterface;
				}
				if (interfaceName == "ParamsOut_TQ_")
				{
					return this.ParametersOutInterface;
				}
			}
			return null;
		}

		// Token: 0x0601CE15 RID: 118293 RVA: 0x009DD190 File Offset: 0x009DB390
		public void ParametersOutProviderInit(object sender, ParametersOutProviderInitEventArgs parametersOutProviderInitEventArgs)
		{
			if (parametersOutProviderInitEventArgs.ParameterOutProperties != null)
			{
				int num = 0;
				foreach (ParameterOutProperty parameterOutProperty in parametersOutProviderInitEventArgs.ParameterOutProperties)
				{
					foreach (object obj in this._matches)
					{
						ParametersOutParametersInTransform.ParamsMatch paramsMatch = (ParametersOutParametersInTransform.ParamsMatch)obj;
						if (paramsMatch.ParamOutName == parameterOutProperty.ParameterName)
						{
							paramsMatch.ParamOutIndex = num;
						}
					}
					num++;
				}
				using (IEnumerator enumerator2 = this._matches.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						ParametersOutParametersInTransform.ParamsMatch paramsMatch2 = (ParametersOutParametersInTransform.ParamsMatch)obj2;
						if (paramsMatch2.ParamOutIndex == -1)
						{
							throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
						}
					}
					return;
				}
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
		}

		// Token: 0x0601CE16 RID: 118294 RVA: 0x009DD2A8 File Offset: 0x009DB4A8
		public void ParametersInConsumerInit(object sender, ParametersInConsumerInitEventArgs parametersInConsumerInitEventArgs)
		{
			if (parametersInConsumerInitEventArgs.ParameterInProperties != null)
			{
				int num = 0;
				foreach (ParameterInProperty parameterInProperty in parametersInConsumerInitEventArgs.ParameterInProperties)
				{
					bool flag = false;
					foreach (object obj in this._matches)
					{
						ParametersOutParametersInTransform.ParamsMatch paramsMatch = (ParametersOutParametersInTransform.ParamsMatch)obj;
						if (paramsMatch.ParamInName == parameterInProperty.ParameterName)
						{
							paramsMatch.ParamInIndex = num;
							flag = true;
						}
					}
					num++;
					if (parameterInProperty.Required && !flag)
					{
						throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
					}
				}
				using (IEnumerator enumerator2 = this._matches.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						ParametersOutParametersInTransform.ParamsMatch paramsMatch2 = (ParametersOutParametersInTransform.ParamsMatch)obj2;
						if (paramsMatch2.ParamInIndex == -1)
						{
							throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
						}
					}
					goto IL_0114;
				}
				goto IL_0104;
				IL_0114:
				this._numParams = parametersInConsumerInitEventArgs.ParameterInProperties.Length;
				return;
			}
			IL_0104:
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
		}

		// Token: 0x0601CE17 RID: 118295 RVA: 0x009DD3F4 File Offset: 0x009DB5F4
		public void ParametersOutReady(object sender, ParametersOutReadyEventArgs parametersOutReadyEventArgs)
		{
			ParametersInReadyEventArgs e = new ParametersInReadyEventArgs();
			e.ParameterValues = new string[this._numParams];
			if (parametersOutReadyEventArgs.ParameterValues != null)
			{
				for (int i = 0; i < this._numParams; i++)
				{
					bool flag = false;
					foreach (object obj in this._matches)
					{
						ParametersOutParametersInTransform.ParamsMatch paramsMatch = (ParametersOutParametersInTransform.ParamsMatch)obj;
						if (paramsMatch.ParamInIndex == i)
						{
							if (paramsMatch.ParamOutIndex >= 0 && paramsMatch.ParamOutIndex < parametersOutReadyEventArgs.ParameterValues.Length)
							{
								e.ParameterValues[i] = parametersOutReadyEventArgs.ParameterValues[paramsMatch.ParamOutIndex];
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

		// Token: 0x0601CE18 RID: 118296 RVA: 0x009DD500 File Offset: 0x009DB700
		public void NoParametersOut(object sender, EventArgs e)
		{
			this.NoParametersIn(this, null);
		}

		// Token: 0x0601CE19 RID: 118297 RVA: 0x009DD50F File Offset: 0x009DB70F
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.ServerAndClient;
		}

		// Token: 0x0601CE1A RID: 118298 RVA: 0x009DD512 File Offset: 0x009DB712
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CE1B RID: 118299 RVA: 0x009DD514 File Offset: 0x009DB714
		public void PartCommunicationInit()
		{
			ULS.ShipAssertTag(943285304U, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!", new object[0]);
		}

		// Token: 0x0601CE1C RID: 118300 RVA: 0x009DD531 File Offset: 0x009DB731
		public void PartCommunicationMain()
		{
			ULS.ShipAssertTag(943285305U, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!", new object[0]);
		}

		// Token: 0x0601CE1D RID: 118301 RVA: 0x009DD54E File Offset: 0x009DB74E
		public string GetTransformName()
		{
			return "ParametersOutParametersInTransform";
		}

		// Token: 0x0601CE1E RID: 118302 RVA: 0x009DD558 File Offset: 0x009DB758
		public string GetClientSideRegisterScript()
		{
			string text = string.Empty;
			string text2 = string.Empty;
			foreach (object obj in this._matches)
			{
				ParametersOutParametersInTransform.ParamsMatch paramsMatch = (ParametersOutParametersInTransform.ParamsMatch)obj;
				if (text != string.Empty && text2 != string.Empty)
				{
					text += ",";
					text2 += ",";
				}
				text = text + "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(paramsMatch.ParamOutName) + "\"";
				text2 = text2 + "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(paramsMatch.ParamInName) + "\"";
			}
			return string.Concat(new string[] { "var paramOutNames_TQ_ = new Array(", text, ");\nvar paramInNames_TQ_ = new Array(", text2, ");\nvar ParamsOut_TQ_ = new ParamsOut2In_GetParamsOut(\"ParamsIn_TQ_\", paramOutNames_TQ_, paramInNames_TQ_);var ParamsIn_TQ_ = ParamsOut_TQ_;" });
		}

		// Token: 0x040180B2 RID: 98482
		private const string _providerInterfaceName = "ParamsIn_TQ_";

		// Token: 0x040180B3 RID: 98483
		private const string _consumerInterfaceName = "ParamsOut_TQ_";

		// Token: 0x040180B4 RID: 98484
		private InterfaceProperties _paramsInInterface;

		// Token: 0x040180B5 RID: 98485
		private InterfaceProperties _paramsOutInterface;

		// Token: 0x040180B6 RID: 98486
		private ConnectionRunAt _runAt;

		// Token: 0x040180B7 RID: 98487
		private ArrayList _matches;

		// Token: 0x040180B8 RID: 98488
		private int _numParams;

		// Token: 0x040180B9 RID: 98489
		private int _qualifier;

		// Token: 0x02002EA2 RID: 11938
		internal class ParamsMatch
		{
			// Token: 0x0601CE1F RID: 118303 RVA: 0x009DD660 File Offset: 0x009DB860
			public ParamsMatch(string paramInName, string paramOutName)
			{
				this.ParamInName = paramInName;
				this.ParamOutName = paramOutName;
			}

			// Token: 0x040180BC RID: 98492
			public string ParamOutName = string.Empty;

			// Token: 0x040180BD RID: 98493
			public string ParamInName = string.Empty;

			// Token: 0x040180BE RID: 98494
			public int ParamOutIndex = -1;

			// Token: 0x040180BF RID: 98495
			public int ParamInIndex = -1;
		}
	}
}
