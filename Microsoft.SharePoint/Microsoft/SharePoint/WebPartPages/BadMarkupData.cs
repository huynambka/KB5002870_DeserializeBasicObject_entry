using System;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DE8 RID: 11752
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class BadMarkupData
	{
		// Token: 0x0601C7A7 RID: 116647 RVA: 0x009BAE0B File Offset: 0x009B900B
		public BadMarkupData()
		{
		}

		// Token: 0x0601C7A8 RID: 116648 RVA: 0x009BAE14 File Offset: 0x009B9014
		public BadMarkupData(Type representableWebPartType, string errorMessage, string errorDetails, string designText, string sourcePreamble, string allRegisterDirectives)
		{
			this.m_representableWebPartType = ((representableWebPartType != null) ? representableWebPartType.ToString() : string.Empty);
			this.m_errorMessage = ((errorMessage != null) ? errorMessage : string.Empty);
			this.m_errorDetails = ((errorDetails != null) ? errorDetails : string.Empty);
			this.m_designText = ((designText != null) ? designText : string.Empty);
			this.m_designTextPreamble = ((sourcePreamble != null) ? sourcePreamble : string.Empty);
			this.m_allRegisterDirectives = ((allRegisterDirectives != null) ? allRegisterDirectives : string.Empty);
		}

		// Token: 0x0601C7A9 RID: 116649 RVA: 0x009BAEA0 File Offset: 0x009B90A0
		public string ObtainOriginalSource()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(this.SourcePreamble);
			stringBuilder.Append(this.DesignText);
			return stringBuilder.ToString();
		}

		// Token: 0x0601C7AA RID: 116650 RVA: 0x009BAED4 File Offset: 0x009B90D4
		internal static BadMarkupData GetBadMarkupData(string badMarkupText)
		{
			StringReader stringReader = new StringReader(badMarkupText);
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(BadMarkupData));
			BadMarkupData badMarkupData = null;
			try
			{
				XmlReader xmlReader = XmlReader.Create(stringReader, new XmlReaderSettings
				{
					XmlResolver = null
				});
				badMarkupData = (BadMarkupData)xmlSerializer.Deserialize(xmlReader);
			}
			catch (Exception)
			{
				return null;
			}
			return badMarkupData;
		}

		// Token: 0x170093F9 RID: 37881
		// (get) Token: 0x0601C7AB RID: 116651 RVA: 0x009BAF3C File Offset: 0x009B913C
		// (set) Token: 0x0601C7AC RID: 116652 RVA: 0x009BAF44 File Offset: 0x009B9144
		public string RepresentableWebPartType
		{
			get
			{
				return this.m_representableWebPartType;
			}
			set
			{
				this.m_representableWebPartType = value;
			}
		}

		// Token: 0x170093FA RID: 37882
		// (get) Token: 0x0601C7AD RID: 116653 RVA: 0x009BAF4D File Offset: 0x009B914D
		// (set) Token: 0x0601C7AE RID: 116654 RVA: 0x009BAF55 File Offset: 0x009B9155
		public string ErrorMessage
		{
			get
			{
				return this.m_errorMessage;
			}
			set
			{
				this.m_errorMessage = value;
			}
		}

		// Token: 0x170093FB RID: 37883
		// (get) Token: 0x0601C7AF RID: 116655 RVA: 0x009BAF5E File Offset: 0x009B915E
		// (set) Token: 0x0601C7B0 RID: 116656 RVA: 0x009BAF66 File Offset: 0x009B9166
		public string ErrorDetails
		{
			get
			{
				return this.m_errorDetails;
			}
			set
			{
				this.m_errorDetails = value;
			}
		}

		// Token: 0x170093FC RID: 37884
		// (get) Token: 0x0601C7B1 RID: 116657 RVA: 0x009BAF6F File Offset: 0x009B916F
		// (set) Token: 0x0601C7B2 RID: 116658 RVA: 0x009BAF77 File Offset: 0x009B9177
		public string DesignText
		{
			get
			{
				return this.m_designText;
			}
			set
			{
				this.m_designText = value;
			}
		}

		// Token: 0x170093FD RID: 37885
		// (get) Token: 0x0601C7B3 RID: 116659 RVA: 0x009BAF80 File Offset: 0x009B9180
		// (set) Token: 0x0601C7B4 RID: 116660 RVA: 0x009BAF88 File Offset: 0x009B9188
		public string SourcePreamble
		{
			get
			{
				return this.m_designTextPreamble;
			}
			set
			{
				this.m_designTextPreamble = value;
			}
		}

		// Token: 0x170093FE RID: 37886
		// (get) Token: 0x0601C7B5 RID: 116661 RVA: 0x009BAF91 File Offset: 0x009B9191
		// (set) Token: 0x0601C7B6 RID: 116662 RVA: 0x009BAF99 File Offset: 0x009B9199
		public string AllRegisterDirectives
		{
			get
			{
				return this.m_allRegisterDirectives;
			}
			set
			{
				this.m_allRegisterDirectives = value;
			}
		}

		// Token: 0x04017BFA RID: 97274
		private string m_representableWebPartType;

		// Token: 0x04017BFB RID: 97275
		private string m_errorMessage;

		// Token: 0x04017BFC RID: 97276
		private string m_errorDetails;

		// Token: 0x04017BFD RID: 97277
		private string m_designText;

		// Token: 0x04017BFE RID: 97278
		private string m_designTextPreamble;

		// Token: 0x04017BFF RID: 97279
		private string m_allRegisterDirectives;
	}
}
