using System;
using System.IO;
using System.Text;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003027 RID: 12327
	internal class SourceContent
	{
		// Token: 0x1700995E RID: 39262
		// (get) Token: 0x0601DD71 RID: 122225 RVA: 0x00A4F1B5 File Offset: 0x00A4D3B5
		// (set) Token: 0x0601DD72 RID: 122226 RVA: 0x00A4F1BD File Offset: 0x00A4D3BD
		public string SrcType
		{
			get
			{
				return this._sourceType;
			}
			set
			{
				this._sourceType = value;
			}
		}

		// Token: 0x1700995F RID: 39263
		// (get) Token: 0x0601DD73 RID: 122227 RVA: 0x00A4F1C6 File Offset: 0x00A4D3C6
		// (set) Token: 0x0601DD74 RID: 122228 RVA: 0x00A4F1CE File Offset: 0x00A4D3CE
		public string AssemblyName
		{
			get
			{
				return this._assemblyName;
			}
			set
			{
				this._assemblyName = value;
			}
		}

		// Token: 0x17009960 RID: 39264
		// (get) Token: 0x0601DD75 RID: 122229 RVA: 0x00A4F1D7 File Offset: 0x00A4D3D7
		// (set) Token: 0x0601DD76 RID: 122230 RVA: 0x00A4F1DF File Offset: 0x00A4D3DF
		public string Namespace
		{
			get
			{
				return this._namespace;
			}
			set
			{
				this._namespace = value;
			}
		}

		// Token: 0x17009961 RID: 39265
		// (get) Token: 0x0601DD77 RID: 122231 RVA: 0x00A4F1E8 File Offset: 0x00A4D3E8
		// (set) Token: 0x0601DD78 RID: 122232 RVA: 0x00A4F1F0 File Offset: 0x00A4D3F0
		public string TagPrefix
		{
			get
			{
				return this._tagPrefix;
			}
			set
			{
				this._tagPrefix = value;
			}
		}

		// Token: 0x17009962 RID: 39266
		// (get) Token: 0x0601DD79 RID: 122233 RVA: 0x00A4F1F9 File Offset: 0x00A4D3F9
		// (set) Token: 0x0601DD7A RID: 122234 RVA: 0x00A4F201 File Offset: 0x00A4D401
		public string Source
		{
			get
			{
				return this._source;
			}
			set
			{
				this._source = value;
			}
		}

		// Token: 0x0601DD7B RID: 122235 RVA: 0x00A4F20C File Offset: 0x00A4D40C
		public static SourceContent GetContentFromSource(StringReader stringReader)
		{
			SourceContent sourceContent = new SourceContent();
			sourceContent.SrcType = stringReader.ReadLine();
			if (sourceContent.SrcType == "TAG" || sourceContent.SrcType == "TAG2" || sourceContent.SrcType == "VSMARKUP")
			{
				sourceContent.AssemblyName = stringReader.ReadLine();
				sourceContent.Namespace = stringReader.ReadLine();
				if (sourceContent.SrcType != "TAG")
				{
					sourceContent.TagPrefix = stringReader.ReadLine();
				}
				sourceContent.Source = stringReader.ReadToEnd().Trim();
			}
			else if (sourceContent.SrcType == "DWP")
			{
				sourceContent.Source = stringReader.ReadToEnd().Trim();
			}
			else if (sourceContent.SrcType == "BADMARKUP")
			{
				sourceContent.Source = stringReader.ReadToEnd().Trim();
			}
			return sourceContent;
		}

		// Token: 0x0601DD7C RID: 122236 RVA: 0x00A4F2F4 File Offset: 0x00A4D4F4
		public string GetPreamble()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(this.SrcType);
			if (this.SrcType == "TAG" || this.SrcType == "TAG2" || this.SrcType == "VSMARKUP")
			{
				stringBuilder.AppendLine((this.AssemblyName == null) ? string.Empty : this.AssemblyName);
				stringBuilder.AppendLine((this.Namespace == null) ? string.Empty : this.Namespace);
				if (this.SrcType != "TAG")
				{
					stringBuilder.AppendLine((this.TagPrefix == null) ? string.Empty : this.TagPrefix);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04018FCF RID: 102351
		private string _sourceType;

		// Token: 0x04018FD0 RID: 102352
		private string _assemblyName;

		// Token: 0x04018FD1 RID: 102353
		private string _namespace;

		// Token: 0x04018FD2 RID: 102354
		private string _tagPrefix;

		// Token: 0x04018FD3 RID: 102355
		private string _source;
	}
}
