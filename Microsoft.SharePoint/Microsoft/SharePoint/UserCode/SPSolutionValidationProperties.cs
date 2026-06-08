using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F8A RID: 8074
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPSolutionValidationProperties
	{
		// Token: 0x06013E8C RID: 81548 RVA: 0x007B5494 File Offset: 0x007B3694
		internal SPSolutionValidationProperties(SPSite site, SPUserCodeSolutionPackage solutionPackage)
		{
			this.site = site;
			this.solutionPackage = solutionPackage;
		}

		// Token: 0x17006019 RID: 24601
		// (get) Token: 0x06013E8D RID: 81549 RVA: 0x007B54AA File Offset: 0x007B36AA
		public SPSite Site
		{
			get
			{
				return this.site;
			}
		}

		// Token: 0x1700601A RID: 24602
		// (get) Token: 0x06013E8E RID: 81550 RVA: 0x007B54B2 File Offset: 0x007B36B2
		// (set) Token: 0x06013E8F RID: 81551 RVA: 0x007B54BA File Offset: 0x007B36BA
		public bool Valid
		{
			get
			{
				return this.valid;
			}
			set
			{
				this.valid = value;
			}
		}

		// Token: 0x1700601B RID: 24603
		// (get) Token: 0x06013E90 RID: 81552 RVA: 0x007B54C4 File Offset: 0x007B36C4
		// (set) Token: 0x06013E91 RID: 81553 RVA: 0x007B54F4 File Offset: 0x007B36F4
		public string ValidationErrorMessage
		{
			get
			{
				return (this.validationErrorMessage == null) ? SPResource.GetString("SolutionValidatorFailure", new object[0]) : this.validationErrorMessage;
			}
			set
			{
				if (value != null && value.Length > SPSolutionValidationProperties.maxValidationErrorMessageLength)
				{
					string @string = SPResource.GetString("SolutionValidationErrorMessageTooLong", new object[] { SPSolutionValidationProperties.maxValidationErrorMessageLength });
					throw new ArgumentException(@string);
				}
				this.validationErrorMessage = value;
			}
		}

		// Token: 0x1700601C RID: 24604
		// (get) Token: 0x06013E92 RID: 81554 RVA: 0x007B553F File Offset: 0x007B373F
		// (set) Token: 0x06013E93 RID: 81555 RVA: 0x007B5548 File Offset: 0x007B3748
		public string ValidationErrorUrl
		{
			get
			{
				return this.validationErrorUrl;
			}
			set
			{
				if (value != null && value.Length > SPSolutionValidationProperties.maxValidationErrorUrlLength)
				{
					string @string = SPResource.GetString("SolutionValidationErrorUrlTooLong", new object[] { SPSolutionValidationProperties.maxValidationErrorUrlLength });
					throw new ArgumentException(@string);
				}
				this.validationErrorUrl = value;
			}
		}

		// Token: 0x1700601D RID: 24605
		// (get) Token: 0x06013E94 RID: 81556 RVA: 0x007B5594 File Offset: 0x007B3794
		public string Name
		{
			get
			{
				string text = null;
				if (this.solutionPackage != null)
				{
					text = this.solutionPackage.Name;
				}
				return text;
			}
		}

		// Token: 0x1700601E RID: 24606
		// (get) Token: 0x06013E95 RID: 81557 RVA: 0x007B55B8 File Offset: 0x007B37B8
		public Guid SolutionId
		{
			get
			{
				Guid guid = Guid.Empty;
				if (this.solutionPackage != null)
				{
					guid = this.solutionPackage.SolutionId;
				}
				return guid;
			}
		}

		// Token: 0x1700601F RID: 24607
		// (get) Token: 0x06013E96 RID: 81558 RVA: 0x007B55E0 File Offset: 0x007B37E0
		public string Id
		{
			get
			{
				string text = string.Empty;
				if (this.solutionPackage != null)
				{
					text = this.solutionPackage.SolutionHash;
				}
				return text;
			}
		}

		// Token: 0x17006020 RID: 24608
		// (get) Token: 0x06013E97 RID: 81559 RVA: 0x007B5608 File Offset: 0x007B3808
		public SPSolutionFile PackageFile
		{
			get
			{
				if (this.packageFile == null)
				{
					this.packageFile = new SPSolutionFile(this.solutionPackage.TempDirectory, null, this.solutionPackage.Name);
				}
				return this.packageFile;
			}
		}

		// Token: 0x17006021 RID: 24609
		// (get) Token: 0x06013E98 RID: 81560 RVA: 0x007B563C File Offset: 0x007B383C
		public ReadOnlyCollection<SPSolutionFile> Files
		{
			get
			{
				if (this.files == null)
				{
					List<SPSolutionPackage.SolutionFile> solutionPackageFiles = this.solutionPackage.SolutionPackageFiles;
					int count = solutionPackageFiles.Count;
					if (count > 0)
					{
						SPSolutionFile[] array = new SPSolutionFile[count];
						for (int i = 0; i < count; i++)
						{
							array[i] = new SPSolutionFile(this.solutionPackage.CabExtractDirectory, solutionPackageFiles[i].FileDir, solutionPackageFiles[i].FileName);
						}
						this.files = new ReadOnlyCollection<SPSolutionFile>(array);
					}
				}
				return this.files;
			}
		}

		// Token: 0x0400D104 RID: 53508
		private SPSite site;

		// Token: 0x0400D105 RID: 53509
		private SPUserCodeSolutionPackage solutionPackage;

		// Token: 0x0400D106 RID: 53510
		private bool valid;

		// Token: 0x0400D107 RID: 53511
		private string validationErrorMessage;

		// Token: 0x0400D108 RID: 53512
		private string validationErrorUrl;

		// Token: 0x0400D109 RID: 53513
		private SPSolutionFile packageFile;

		// Token: 0x0400D10A RID: 53514
		private ReadOnlyCollection<SPSolutionFile> files;

		// Token: 0x0400D10B RID: 53515
		private static int maxValidationErrorMessageLength = 4000;

		// Token: 0x0400D10C RID: 53516
		private static int maxValidationErrorUrlLength = 4000;
	}
}
