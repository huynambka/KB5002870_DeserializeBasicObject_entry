using System;
using System.Security.Permissions;
using System.Xml.Xsl;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DC0 RID: 11712
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ArgumentClassWrapper
	{
		// Token: 0x170093BA RID: 37818
		// (get) Token: 0x0601C67B RID: 116347 RVA: 0x009B18FC File Offset: 0x009AFAFC
		internal XsltArgumentList XmlArguments
		{
			get
			{
				return this._xmlArguments;
			}
		}

		// Token: 0x170093BB RID: 37819
		// (get) Token: 0x0601C67C RID: 116348 RVA: 0x009B1904 File Offset: 0x009AFB04
		internal XsltArgumentList XslArguments
		{
			get
			{
				return this._xslArguments;
			}
		}

		// Token: 0x0601C67D RID: 116349 RVA: 0x009B190C File Offset: 0x009AFB0C
		public void SetXmlMode()
		{
			this._xmlMode = true;
			this._xmlArguments = new XsltArgumentList();
		}

		// Token: 0x0601C67E RID: 116350 RVA: 0x009B1920 File Offset: 0x009AFB20
		public void SetXslMode()
		{
			this._xslArguments = new XsltArgumentList();
		}

		// Token: 0x0601C67F RID: 116351 RVA: 0x009B192D File Offset: 0x009AFB2D
		private void AddParam(XsltArgumentList argumentList, string name, string namespaceUri, object parameter)
		{
			if (argumentList.GetParam(name, namespaceUri) != null)
			{
				argumentList.RemoveParam(name, namespaceUri);
			}
			argumentList.AddParam(name, namespaceUri, parameter);
		}

		// Token: 0x0601C680 RID: 116352 RVA: 0x009B194C File Offset: 0x009AFB4C
		public XsltArgumentList GetXmlArguments()
		{
			if (this._xmlMode)
			{
				return this._xmlArguments;
			}
			return null;
		}

		// Token: 0x0601C681 RID: 116353 RVA: 0x009B195E File Offset: 0x009AFB5E
		public XsltArgumentList GetXsltArguments()
		{
			if (!this._xmlMode)
			{
				return this._xslArguments;
			}
			return null;
		}

		// Token: 0x0601C682 RID: 116354 RVA: 0x009B1970 File Offset: 0x009AFB70
		public void AddExtensionObject(string namespaceURI, object value)
		{
			if (this._xmlArguments != null)
			{
				this._xmlArguments.AddExtensionObject(namespaceURI, value);
			}
			if (this._xslArguments != null)
			{
				this._xslArguments.AddExtensionObject(namespaceURI, value);
			}
		}

		// Token: 0x0601C683 RID: 116355 RVA: 0x009B199C File Offset: 0x009AFB9C
		public void AddParameter(string localName, string namespaceURI, object value)
		{
			if (this._xmlArguments != null)
			{
				this.AddParam(this._xmlArguments, localName, namespaceURI, value);
			}
			if (this._xslArguments != null)
			{
				this.AddParam(this._xslArguments, localName, namespaceURI, value);
			}
		}

		// Token: 0x0601C684 RID: 116356 RVA: 0x009B19CC File Offset: 0x009AFBCC
		public void ClearExtensionObjects()
		{
			if (this._xmlArguments != null)
			{
				this._xmlArguments.Clear();
			}
			if (this._xslArguments != null)
			{
				this._xslArguments.Clear();
			}
		}

		// Token: 0x0601C685 RID: 116357 RVA: 0x009B19F4 File Offset: 0x009AFBF4
		public void ClearParameters()
		{
			if (this._xmlArguments != null)
			{
				this._xmlArguments.Clear();
			}
			if (this._xslArguments != null)
			{
				this._xslArguments.Clear();
			}
		}

		// Token: 0x0601C686 RID: 116358 RVA: 0x009B1A1C File Offset: 0x009AFC1C
		public object GetExtensionObject(string namespaceURI)
		{
			if (this._xmlArguments != null)
			{
				return this._xmlArguments.GetExtensionObject(namespaceURI);
			}
			if (this._xslArguments != null)
			{
				return this._xslArguments.GetExtensionObject(namespaceURI);
			}
			return null;
		}

		// Token: 0x0601C687 RID: 116359 RVA: 0x009B1A49 File Offset: 0x009AFC49
		public object GetParameter(string localName, string namespaceURI)
		{
			if (this._xmlArguments != null)
			{
				return this._xmlArguments.GetParam(localName, namespaceURI);
			}
			if (this._xslArguments != null)
			{
				return this._xslArguments.GetParam(localName, namespaceURI);
			}
			return null;
		}

		// Token: 0x0601C688 RID: 116360 RVA: 0x009B1A78 File Offset: 0x009AFC78
		public void RemoveExtensionObject(string namespaceURI)
		{
			if (this._xmlArguments != null)
			{
				this._xmlArguments.RemoveExtensionObject(namespaceURI);
			}
			if (this._xslArguments != null)
			{
				this._xslArguments.RemoveExtensionObject(namespaceURI);
			}
		}

		// Token: 0x0601C689 RID: 116361 RVA: 0x009B1AA4 File Offset: 0x009AFCA4
		public void RemoveParameter(string localName, string namespaceURI)
		{
			if (this._xmlArguments != null)
			{
				this._xmlArguments.RemoveParam(localName, namespaceURI);
			}
			if (this._xslArguments != null)
			{
				this._xslArguments.RemoveParam(localName, namespaceURI);
			}
		}

		// Token: 0x0601C68A RID: 116362 RVA: 0x009B1AD4 File Offset: 0x009AFCD4
		public void SetExtensionObject(string namespaceURI, object value)
		{
			if (this._xmlArguments != null)
			{
				this._xmlArguments.RemoveExtensionObject(namespaceURI);
				this._xmlArguments.AddExtensionObject(namespaceURI, value);
			}
			if (this._xslArguments != null)
			{
				this._xslArguments.RemoveExtensionObject(namespaceURI);
				this._xslArguments.AddExtensionObject(namespaceURI, value);
			}
		}

		// Token: 0x0601C68B RID: 116363 RVA: 0x009B1B25 File Offset: 0x009AFD25
		public void SetParameter(string localName, string namespaceURI, object value)
		{
			if (this._xmlArguments != null)
			{
				this._xmlArguments.AddParam(localName, namespaceURI, value);
			}
			if (this._xslArguments != null)
			{
				this._xslArguments.AddParam(localName, namespaceURI, value);
			}
		}

		// Token: 0x040179F3 RID: 96755
		private XsltArgumentList _xmlArguments;

		// Token: 0x040179F4 RID: 96756
		private XsltArgumentList _xslArguments;

		// Token: 0x040179F5 RID: 96757
		private bool _xmlMode;
	}
}
