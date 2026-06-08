using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D19 RID: 11545
	[Serializable]
	internal class DomainRunner
	{
		// Token: 0x0601BEFF RID: 114431 RVA: 0x0097D06C File Offset: 0x0097B26C
		public DomainRunner(GenerateCustomXsl delg, string Xsl, Dictionary<string, Tuple<string, DateTime, byte>> dict, STransform baseXslt, string baseViewID, string templateType, string viewStyleID, Guid correlationId)
		{
			this._delegate = delg;
			this._baseXslt = baseXslt;
			this._xsl = Xsl;
			this._baseViewID = baseViewID;
			this._templateType = templateType;
			this._viewStyleID = viewStyleID;
			this._correlationId = correlationId;
			if (dict != null)
			{
				this.m_dict = new Dictionary<string, Tuple<string, DateTime, byte>>(dict);
			}
		}

		// Token: 0x0601BF00 RID: 114432 RVA: 0x0097D0D0 File Offset: 0x0097B2D0
		public DomainRunner(GenerateCustomXslEx delg, string webUrl, string Xsl, Dictionary<string, Tuple<string, DateTime, byte>> dict, STransform baseXslt, string baseViewID, string templateType, string viewStyleID, Guid correlationId)
		{
			this._delegate2 = delg;
			this._webUrl = webUrl;
			this._baseXslt = baseXslt;
			this._xsl = Xsl;
			this._baseViewID = baseViewID;
			this._templateType = templateType;
			this._viewStyleID = viewStyleID;
			this._correlationId = correlationId;
			if (dict != null)
			{
				this.m_dict = new Dictionary<string, Tuple<string, DateTime, byte>>(dict);
			}
		}

		// Token: 0x0601BF01 RID: 114433 RVA: 0x0097D13C File Offset: 0x0097B33C
		public void Invoke()
		{
			ULS.CorrelationStart(this._correlationId);
			if (this._delegate != null)
			{
				try
				{
					AppDomain.CurrentDomain.SetData("CustomizedXsl", this._delegate(this._baseXslt, this._xsl, this._baseViewID, this._templateType, this._viewStyleID));
					goto IL_0151;
				}
				catch (Exception ex)
				{
					AppDomain.CurrentDomain.SetData("CustomizedXsl", null);
					ULS.SendTraceTag(1630827577U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Error while delta-compile custom Xsl: " + ex.ToString() });
					goto IL_0151;
				}
			}
			if (this._delegate2 != null)
			{
				try
				{
					AppDomain.CurrentDomain.SetData("CustomizeXslDictionary", this.m_dict);
					AppDomain.CurrentDomain.SetData("CustomizedXsl", this._delegate2(this._baseXslt, this._webUrl, this._xsl, this._baseViewID, this._templateType, this._viewStyleID));
				}
				catch (Exception ex2)
				{
					AppDomain.CurrentDomain.SetData("CustomizedXsl", null);
					ULS.SendTraceTag(1701394797U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Error while delta-compile custom Xsl for dataformwebpart: " + ex2.ToString() });
				}
				finally
				{
					AppDomain.CurrentDomain.SetData("CustomizeXslDictionary", null);
				}
			}
			IL_0151:
			ULS.CorrelationEnd();
		}

		// Token: 0x0601BF02 RID: 114434 RVA: 0x0097D2C8 File Offset: 0x0097B4C8
		public void Invoke2()
		{
			Thread thread = new Thread(new ThreadStart(this.Invoke), 1048576);
			thread.Start();
			thread.Join();
		}

		// Token: 0x0401759D RID: 95645
		private GenerateCustomXsl _delegate;

		// Token: 0x0401759E RID: 95646
		private GenerateCustomXslEx _delegate2;

		// Token: 0x0401759F RID: 95647
		private STransform _baseXslt;

		// Token: 0x040175A0 RID: 95648
		private string _xsl;

		// Token: 0x040175A1 RID: 95649
		private string _webUrl;

		// Token: 0x040175A2 RID: 95650
		private string _baseViewID;

		// Token: 0x040175A3 RID: 95651
		private string _templateType;

		// Token: 0x040175A4 RID: 95652
		private string _viewStyleID;

		// Token: 0x040175A5 RID: 95653
		private Guid _correlationId;

		// Token: 0x040175A6 RID: 95654
		private Dictionary<string, Tuple<string, DateTime, byte>> m_dict = new Dictionary<string, Tuple<string, DateTime, byte>>();
	}
}
