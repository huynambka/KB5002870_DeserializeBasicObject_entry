using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000874 RID: 2164
	[Guid("26EED503-127D-496b-9712-0BE99B799ED6")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPDocumentConverter : SPPersistedObject
	{
		// Token: 0x170018CA RID: 6346
		// (get) Token: 0x060058C3 RID: 22723 RVA: 0x002AC240 File Offset: 0x002AA440
		public static int MinAllowedTimeout
		{
			get
			{
				return SPDocumentConverter._MinTimeout;
			}
		}

		// Token: 0x170018CB RID: 6347
		// (get) Token: 0x060058C4 RID: 22724 RVA: 0x002AC247 File Offset: 0x002AA447
		public static int MaxAllowedTimeout
		{
			get
			{
				return SPDocumentConverter._MaxTimeout;
			}
		}

		// Token: 0x170018CC RID: 6348
		// (get) Token: 0x060058C5 RID: 22725 RVA: 0x002AC24E File Offset: 0x002AA44E
		public static int MinAllowedFileSize
		{
			get
			{
				return SPDocumentConverter._MinFileSize;
			}
		}

		// Token: 0x170018CD RID: 6349
		// (get) Token: 0x060058C6 RID: 22726 RVA: 0x002AC255 File Offset: 0x002AA455
		public static int MaxAllowedFileSize
		{
			get
			{
				return SPDocumentConverter._MaxFileSize;
			}
		}

		// Token: 0x170018CE RID: 6350
		// (get) Token: 0x060058C7 RID: 22727 RVA: 0x002AC25C File Offset: 0x002AA45C
		public static int NoFileSizeLimit
		{
			get
			{
				return SPDocumentConverter._NoFileSizeLimit;
			}
		}

		// Token: 0x170018CF RID: 6351
		// (get) Token: 0x060058C8 RID: 22728 RVA: 0x002AC263 File Offset: 0x002AA463
		public static int MinAllowedRetries
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170018D0 RID: 6352
		// (get) Token: 0x060058C9 RID: 22729 RVA: 0x002AC266 File Offset: 0x002AA466
		public static int MaxAllowedRetries
		{
			get
			{
				return SPDocumentConverter._MaxRetries;
			}
		}

		// Token: 0x170018D1 RID: 6353
		// (get) Token: 0x060058CA RID: 22730 RVA: 0x002AC26D File Offset: 0x002AA46D
		public static string DefaultTransformUIPage
		{
			get
			{
				return SPDocumentConverter._DefaultTransformUIPage;
			}
		}

		// Token: 0x170018D2 RID: 6354
		// (get) Token: 0x060058CB RID: 22731 RVA: 0x002AC274 File Offset: 0x002AA474
		// (set) Token: 0x060058CC RID: 22732 RVA: 0x002AC27C File Offset: 0x002AA47C
		public Guid ConverterId
		{
			get
			{
				return this.m_transformerId;
			}
			set
			{
				this.m_transformerId = value;
			}
		}

		// Token: 0x170018D3 RID: 6355
		// (get) Token: 0x060058CD RID: 22733 RVA: 0x002AC285 File Offset: 0x002AA485
		public override string DisplayName
		{
			get
			{
				return this.DCE.Name;
			}
		}

		// Token: 0x170018D4 RID: 6356
		// (get) Token: 0x060058CE RID: 22734 RVA: 0x002AC292 File Offset: 0x002AA492
		public string ConvertFrom
		{
			get
			{
				return this.DCE.From;
			}
		}

		// Token: 0x170018D5 RID: 6357
		// (get) Token: 0x060058CF RID: 22735 RVA: 0x002AC29F File Offset: 0x002AA49F
		public string ConvertTo
		{
			get
			{
				return this.DCE.To;
			}
		}

		// Token: 0x170018D6 RID: 6358
		// (get) Token: 0x060058D0 RID: 22736 RVA: 0x002AC2AC File Offset: 0x002AA4AC
		public string App
		{
			get
			{
				return this.DCE.App;
			}
		}

		// Token: 0x170018D7 RID: 6359
		// (get) Token: 0x060058D1 RID: 22737 RVA: 0x002AC2B9 File Offset: 0x002AA4B9
		public string ConverterUIPage
		{
			get
			{
				if (string.IsNullOrEmpty(this.DCE.ConverterUIPage))
				{
					return SPDocumentConverter.DefaultTransformUIPage;
				}
				return this.DCE.ConverterUIPage;
			}
		}

		// Token: 0x170018D8 RID: 6360
		// (get) Token: 0x060058D2 RID: 22738 RVA: 0x002AC2DE File Offset: 0x002AA4DE
		public string ConverterSpecificSettingsUI
		{
			get
			{
				return this.DCE.ConverterSpecificSettingsUI;
			}
		}

		// Token: 0x170018D9 RID: 6361
		// (get) Token: 0x060058D3 RID: 22739 RVA: 0x002AC2EB File Offset: 0x002AA4EB
		public string ConverterSettingsForContentType
		{
			get
			{
				return this.DCE.ConverterSettingsForContentType;
			}
		}

		// Token: 0x170018DA RID: 6362
		// (get) Token: 0x060058D4 RID: 22740 RVA: 0x002AC2F8 File Offset: 0x002AA4F8
		// (set) Token: 0x060058D5 RID: 22741 RVA: 0x002AC300 File Offset: 0x002AA500
		public bool DisplayInUI
		{
			get
			{
				return this.m_fDisplayInUI;
			}
			set
			{
				this.m_fDisplayInUI = value;
			}
		}

		// Token: 0x170018DB RID: 6363
		// (get) Token: 0x060058D6 RID: 22742 RVA: 0x002AC309 File Offset: 0x002AA509
		// (set) Token: 0x060058D7 RID: 22743 RVA: 0x002AC314 File Offset: 0x002AA514
		public int Timeout
		{
			get
			{
				return this.m_nTimeout;
			}
			set
			{
				if (value < SPDocumentConverter.MinAllowedTimeout || value > SPDocumentConverter.MaxAllowedTimeout)
				{
					throw new ArgumentException(SPResource.GetString("DocTransOMInvalidTimeout", new object[]
					{
						SPDocumentConverter.MinAllowedTimeout,
						SPDocumentConverter.MaxAllowedTimeout
					}));
				}
				this.m_nTimeout = value;
			}
		}

		// Token: 0x170018DC RID: 6364
		// (get) Token: 0x060058D8 RID: 22744 RVA: 0x002AC36A File Offset: 0x002AA56A
		// (set) Token: 0x060058D9 RID: 22745 RVA: 0x002AC374 File Offset: 0x002AA574
		public int Retries
		{
			get
			{
				return this.m_cRetries;
			}
			set
			{
				if (value < SPDocumentConverter.MinAllowedRetries || value > SPDocumentConverter.MaxAllowedRetries)
				{
					throw new ArgumentException(SPResource.GetString("DocTransOMInvalidRetries", new object[]
					{
						SPDocumentConverter.MinAllowedRetries,
						SPDocumentConverter.MaxAllowedRetries
					}));
				}
				this.m_cRetries = value;
			}
		}

		// Token: 0x170018DD RID: 6365
		// (get) Token: 0x060058DA RID: 22746 RVA: 0x002AC3CA File Offset: 0x002AA5CA
		// (set) Token: 0x060058DB RID: 22747 RVA: 0x002AC3D4 File Offset: 0x002AA5D4
		public int MaxFileSize
		{
			get
			{
				return this.m_nMaxFileSize;
			}
			set
			{
				if (value != SPDocumentConverter.NoFileSizeLimit && (value < SPDocumentConverter.MinAllowedFileSize || value > SPDocumentConverter.MaxAllowedFileSize))
				{
					throw new ArgumentException(SPResource.GetString("DocTransOMInvalidMaxFileSize", new object[]
					{
						SPDocumentConverter.MinAllowedFileSize,
						SPDocumentConverter.MaxAllowedFileSize
					}));
				}
				this.m_nMaxFileSize = value;
			}
		}

		// Token: 0x170018DE RID: 6366
		// (get) Token: 0x060058DC RID: 22748 RVA: 0x002AC432 File Offset: 0x002AA632
		// (set) Token: 0x060058DD RID: 22749 RVA: 0x002AC43A File Offset: 0x002AA63A
		public CultureInfo LanguageCulture
		{
			get
			{
				return this.m_ci;
			}
			set
			{
				if (this.m_dce != null && this.m_ci != value)
				{
					this.m_dce = null;
				}
				this.m_ci = value;
			}
		}

		// Token: 0x060058DE RID: 22750 RVA: 0x002AC45B File Offset: 0x002AA65B
		public static bool ValidateTimeout(int Time)
		{
			return Time >= SPDocumentConverter.MinAllowedTimeout && Time <= SPDocumentConverter.MaxAllowedTimeout;
		}

		// Token: 0x060058DF RID: 22751 RVA: 0x002AC472 File Offset: 0x002AA672
		public static bool ValidateRetries(int RetryCount)
		{
			return RetryCount >= SPDocumentConverter.MinAllowedRetries && RetryCount <= SPDocumentConverter.MaxAllowedRetries;
		}

		// Token: 0x060058E0 RID: 22752 RVA: 0x002AC489 File Offset: 0x002AA689
		public static bool ValidateFileSize(int Size)
		{
			return Size >= SPDocumentConverter.MinAllowedFileSize && Size <= SPDocumentConverter.MaxAllowedFileSize;
		}

		// Token: 0x060058E1 RID: 22753 RVA: 0x002AC4A0 File Offset: 0x002AA6A0
		public SPDocumentConverter()
		{
		}

		// Token: 0x060058E2 RID: 22754 RVA: 0x002AC4F0 File Offset: 0x002AA6F0
		public SPDocumentConverter(Guid id, string name, SPPersistedObject parent)
			: base(name, parent, id)
		{
		}

		// Token: 0x060058E3 RID: 22755 RVA: 0x002AC540 File Offset: 0x002AA740
		public bool SupportsFile(string fileName)
		{
			if (fileName == null)
			{
				return false;
			}
			string text = Path.GetExtension(fileName).ToLower(CultureInfo.InvariantCulture);
			if (text.StartsWith("."))
			{
				text = text.Substring(1, text.Length - 1);
			}
			return text == this.ConvertFrom;
		}

		// Token: 0x170018DF RID: 6367
		// (get) Token: 0x060058E4 RID: 22756 RVA: 0x002AC58C File Offset: 0x002AA78C
		private SPDocumentConverterElement DCE
		{
			get
			{
				if (this.m_dce == null)
				{
					SPElementProvider spelementProvider = new SPElementProvider();
					List<SPDocumentConverterElement> list = spelementProvider.QueryForDocumentConverters(base.Parent as SPWebApplication);
					if (list != null)
					{
						foreach (SPDocumentConverterElement spdocumentConverterElement in list)
						{
							if (new Guid(spdocumentConverterElement.Id) == this.ConverterId)
							{
								if (this.LanguageCulture != CultureInfo.InvariantCulture)
								{
									SPElementDefinitionCollection elementDefinitions = spdocumentConverterElement.FeatureDefinition.GetElementDefinitions(this.LanguageCulture);
									using (IEnumerator enumerator2 = ((IEnumerable)elementDefinitions).GetEnumerator())
									{
										while (enumerator2.MoveNext())
										{
											object obj = enumerator2.Current;
											SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
											SPDocumentConverterElement spdocumentConverterElement2 = spelementDefinition as SPDocumentConverterElement;
											if (spdocumentConverterElement2 != null && new Guid(spdocumentConverterElement2.Id) == this.ConverterId)
											{
												this.m_dce = spdocumentConverterElement2;
												break;
											}
										}
										break;
									}
								}
								this.m_dce = spdocumentConverterElement;
								break;
							}
						}
					}
				}
				return this.m_dce;
			}
		}

		// Token: 0x04003604 RID: 13828
		[Persisted]
		private Guid m_transformerId = Guid.Empty;

		// Token: 0x04003605 RID: 13829
		[Persisted]
		private bool m_fDisplayInUI = true;

		// Token: 0x04003606 RID: 13830
		[Persisted]
		private int m_nTimeout = 300;

		// Token: 0x04003607 RID: 13831
		[Persisted]
		private int m_cRetries = 3;

		// Token: 0x04003608 RID: 13832
		[Persisted]
		private int m_nMaxFileSize = SPDocumentConverter.NoFileSizeLimit;

		// Token: 0x04003609 RID: 13833
		private CultureInfo m_ci = CultureInfo.InvariantCulture;

		// Token: 0x0400360A RID: 13834
		private static int _MinTimeout = 3;

		// Token: 0x0400360B RID: 13835
		private static int _MaxTimeout = 1800;

		// Token: 0x0400360C RID: 13836
		private static int _MinFileSize = 1;

		// Token: 0x0400360D RID: 13837
		private static int _MaxFileSize = 999999;

		// Token: 0x0400360E RID: 13838
		private static int _NoFileSizeLimit = -1;

		// Token: 0x0400360F RID: 13839
		private static int _MaxRetries = 5;

		// Token: 0x04003610 RID: 13840
		private static string _DefaultTransformUIPage = "DocTrans.aspx";

		// Token: 0x04003611 RID: 13841
		private SPDocumentConverterElement m_dce;
	}
}
