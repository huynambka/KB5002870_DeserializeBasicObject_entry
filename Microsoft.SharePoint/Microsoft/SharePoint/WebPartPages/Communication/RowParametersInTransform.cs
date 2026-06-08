using System;
using System.Collections;
using System.Globalization;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002EBD RID: 11965
	internal class RowParametersInTransform : Control, ITransformer, IConnector, IRowConsumer, IParametersInProvider
	{
		// Token: 0x170095C3 RID: 38339
		// (get) Token: 0x0601CF0A RID: 118538 RVA: 0x009E4EB4 File Offset: 0x009E30B4
		public string ProviderInterfaceName
		{
			get
			{
				return "ParamsIn_TQ_";
			}
		}

		// Token: 0x170095C4 RID: 38340
		// (get) Token: 0x0601CF0B RID: 118539 RVA: 0x009E4EBB File Offset: 0x009E30BB
		public string ConsumerInterfaceName
		{
			get
			{
				return "Row_TQ_";
			}
		}

		// Token: 0x170095C5 RID: 38341
		// (get) Token: 0x0601CF0C RID: 118540 RVA: 0x009E4EC4 File Offset: 0x009E30C4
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

		// Token: 0x170095C6 RID: 38342
		// (get) Token: 0x0601CF0D RID: 118541 RVA: 0x009E4F08 File Offset: 0x009E3108
		public InterfaceProperties RowInterface
		{
			get
			{
				if (this._rowInterface == null)
				{
					this._rowInterface = new InterfaceProperties(this.ConsumerInterfaceName, "IRowConsumer", 1, ConnectionRunAt.ServerAndClient, this, this.ConsumerInterfaceName, string.Empty, string.Empty);
				}
				return this._rowInterface;
			}
		}

		// Token: 0x170095C7 RID: 38343
		// (get) Token: 0x0601CF0E RID: 118542 RVA: 0x009E4F4C File Offset: 0x009E314C
		// (set) Token: 0x0601CF0F RID: 118543 RVA: 0x009E4F54 File Offset: 0x009E3154
		public ConnectionRunAt RunAt
		{
			get
			{
				return this._runAt;
			}
			set
			{
				this._runAt = value;
			}
		}

		// Token: 0x170095C8 RID: 38344
		// (get) Token: 0x0601CF10 RID: 118544 RVA: 0x009E4F5D File Offset: 0x009E315D
		// (set) Token: 0x0601CF11 RID: 118545 RVA: 0x009E4F65 File Offset: 0x009E3165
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

		// Token: 0x0601CF12 RID: 118546 RVA: 0x009E4F70 File Offset: 0x009E3170
		public RowParametersInTransform(string xformInfo)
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
					this._matches.Add(new RowParametersInTransform.RowParamsMatch(Connection.Decode(array3[0], ConnectionEncoding.XFormEncode), Connection.Decode(array3[1], ConnectionEncoding.XFormEncode)));
				}
			}
			if (this._matches.Count == 0)
			{
				throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationBadXformPersistence"));
			}
		}

		// Token: 0x140000CB RID: 203
		// (add) Token: 0x0601CF13 RID: 118547 RVA: 0x009E5064 File Offset: 0x009E3264
		// (remove) Token: 0x0601CF14 RID: 118548 RVA: 0x009E509C File Offset: 0x009E329C
		public event ParametersInReadyEventHandler ParametersInReady;

		// Token: 0x140000CC RID: 204
		// (add) Token: 0x0601CF15 RID: 118549 RVA: 0x009E50D4 File Offset: 0x009E32D4
		// (remove) Token: 0x0601CF16 RID: 118550 RVA: 0x009E510C File Offset: 0x009E330C
		public event NoParametersInEventHandler NoParametersIn;

		// Token: 0x0601CF17 RID: 118551 RVA: 0x009E5144 File Offset: 0x009E3344
		public InterfaceProperties GetInterfacePropertiesByName(string interfaceName)
		{
			if (interfaceName != null)
			{
				if (interfaceName == "ParamsIn_TQ_")
				{
					return this.ParametersInInterface;
				}
				if (interfaceName == "Row_TQ_")
				{
					return this.RowInterface;
				}
			}
			ULS.ShipAssertTag(943285618U, ULSCat.msoulscat_WSS_WebParts, false, "{0} Invalid Transformer Interface Name", new object[] { interfaceName });
			return null;
		}

		// Token: 0x0601CF18 RID: 118552 RVA: 0x009E51A4 File Offset: 0x009E33A4
		public void RowProviderInit(object sender, RowProviderInitEventArgs rowProviderInitEventArgs)
		{
			if (rowProviderInitEventArgs.FieldList != null)
			{
				int num = 0;
				foreach (string text in rowProviderInitEventArgs.FieldList)
				{
					foreach (object obj in this._matches)
					{
						RowParametersInTransform.RowParamsMatch rowParamsMatch = (RowParametersInTransform.RowParamsMatch)obj;
						if (rowParamsMatch.RowFieldName == text)
						{
							rowParamsMatch.FieldIndex = num;
						}
					}
					num++;
				}
				using (IEnumerator enumerator2 = this._matches.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						RowParametersInTransform.RowParamsMatch rowParamsMatch2 = (RowParametersInTransform.RowParamsMatch)obj2;
						if (rowParamsMatch2.FieldIndex == -1)
						{
							throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
						}
					}
					return;
				}
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
		}

		// Token: 0x0601CF19 RID: 118553 RVA: 0x009E52B8 File Offset: 0x009E34B8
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
						RowParametersInTransform.RowParamsMatch rowParamsMatch = (RowParametersInTransform.RowParamsMatch)obj;
						if (rowParamsMatch.ParameterName == parameterInProperty.ParameterName)
						{
							rowParamsMatch.ParamIndex = num;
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
						RowParametersInTransform.RowParamsMatch rowParamsMatch2 = (RowParametersInTransform.RowParamsMatch)obj2;
						if (rowParamsMatch2.ParamIndex == -1)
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

		// Token: 0x0601CF1A RID: 118554 RVA: 0x009E5404 File Offset: 0x009E3604
		public void RowReady(object sender, RowReadyEventArgs rowReadyEventArgs)
		{
			ParametersInReadyEventArgs e = new ParametersInReadyEventArgs();
			e.ParameterValues = new string[this._numParams];
			if (string.Compare(rowReadyEventArgs.SelectionStatus, "Standard", false, CultureInfo.InvariantCulture) == 0 || string.Compare(rowReadyEventArgs.SelectionStatus, "New", false, CultureInfo.InvariantCulture) == 0)
			{
				for (int i = 0; i < this._numParams; i++)
				{
					bool flag = false;
					if (rowReadyEventArgs.Rows != null && rowReadyEventArgs.Rows[0] != null)
					{
						foreach (object obj in this._matches)
						{
							RowParametersInTransform.RowParamsMatch rowParamsMatch = (RowParametersInTransform.RowParamsMatch)obj;
							if (rowParamsMatch.ParamIndex == i)
							{
								if (rowParamsMatch.FieldIndex >= 0)
								{
									if (rowReadyEventArgs.Rows[0][rowParamsMatch.FieldIndex] != null)
									{
										e.ParameterValues[i] = Utility.PossibleDateToString(rowReadyEventArgs.Rows[0][rowParamsMatch.FieldIndex]);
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
					}
					if (!flag)
					{
						e.ParameterValues[i] = string.Empty;
					}
				}
				this.ParametersInReady(this, e);
				return;
			}
			if (string.Compare(rowReadyEventArgs.SelectionStatus, "None", false, CultureInfo.InvariantCulture) == 0)
			{
				this.NoParametersIn(this, null);
				return;
			}
			throw new ConnectionFailedException(WebPartPageResource.GetString("CommunicationXformEventArgsMissing"));
		}

		// Token: 0x0601CF1B RID: 118555 RVA: 0x009E5598 File Offset: 0x009E3798
		public ConnectionRunAt CanRunAt()
		{
			return ConnectionRunAt.ServerAndClient;
		}

		// Token: 0x0601CF1C RID: 118556 RVA: 0x009E559B File Offset: 0x009E379B
		public void PartCommunicationConnect(string interfaceName, WebPart connectedPart, string connectedInterfaceName, ConnectionRunAt runAt)
		{
		}

		// Token: 0x0601CF1D RID: 118557 RVA: 0x009E559D File Offset: 0x009E379D
		public void PartCommunicationInit()
		{
			ULS.ShipAssertTag(943285625U, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!", new object[0]);
		}

		// Token: 0x0601CF1E RID: 118558 RVA: 0x009E55BA File Offset: 0x009E37BA
		public void PartCommunicationMain()
		{
			ULS.ShipAssertTag(943285626U, ULSCat.msoulscat_WSS_WebParts, false, "IConnector Phase Functions/Events should never be called on a transformer!", new object[0]);
		}

		// Token: 0x0601CF1F RID: 118559 RVA: 0x009E55D7 File Offset: 0x009E37D7
		public string GetTransformName()
		{
			return "RowParamsInXform";
		}

		// Token: 0x0601CF20 RID: 118560 RVA: 0x009E55E0 File Offset: 0x009E37E0
		public string GetClientSideRegisterScript()
		{
			string text = string.Empty;
			string text2 = string.Empty;
			foreach (object obj in this._matches)
			{
				RowParametersInTransform.RowParamsMatch rowParamsMatch = (RowParametersInTransform.RowParamsMatch)obj;
				if (text != string.Empty && text2 != string.Empty)
				{
					text += ",";
					text2 += ",";
				}
				text = text + "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(rowParamsMatch.RowFieldName) + "\"";
				text2 = text2 + "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(rowParamsMatch.ParameterName) + "\"";
			}
			return string.Concat(new string[] { "var fieldNames_TQ_ = new Array(", text, ");\nvar paramNames_TQ_ = new Array(", text2, ");\nvar Row_TQ_ = new Row2ParamsIn_GetRow(\"ParamsIn_TQ_\", fieldNames_TQ_, paramNames_TQ_);var ParamsIn_TQ_ = Row_TQ_;" });
		}

		// Token: 0x0401817D RID: 98685
		private const string _providerInterfaceName = "ParamsIn_TQ_";

		// Token: 0x0401817E RID: 98686
		private const string _consumerInterfaceName = "Row_TQ_";

		// Token: 0x0401817F RID: 98687
		private InterfaceProperties _paramsInInterface;

		// Token: 0x04018180 RID: 98688
		private InterfaceProperties _rowInterface;

		// Token: 0x04018181 RID: 98689
		private ConnectionRunAt _runAt;

		// Token: 0x04018182 RID: 98690
		private ArrayList _matches;

		// Token: 0x04018183 RID: 98691
		private int _numParams;

		// Token: 0x04018184 RID: 98692
		private int _qualifier;

		// Token: 0x02002EBE RID: 11966
		internal class RowParamsMatch
		{
			// Token: 0x0601CF21 RID: 118561 RVA: 0x009E56E8 File Offset: 0x009E38E8
			public RowParamsMatch(string rowFieldName, string paramName)
			{
				this.ParameterName = paramName;
				this.RowFieldName = rowFieldName;
			}

			// Token: 0x04018187 RID: 98695
			public string ParameterName = string.Empty;

			// Token: 0x04018188 RID: 98696
			public string RowFieldName = string.Empty;

			// Token: 0x04018189 RID: 98697
			public int FieldIndex = -1;

			// Token: 0x0401818A RID: 98698
			public int ParamIndex = -1;
		}
	}
}
