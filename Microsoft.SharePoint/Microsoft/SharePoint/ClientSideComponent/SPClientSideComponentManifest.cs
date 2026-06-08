using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x02001057 RID: 4183
	[DataContract]
	public abstract class SPClientSideComponentManifest : SPClientSideManifestBase
	{
		// Token: 0x1700336B RID: 13163
		// (get) Token: 0x0600A97C RID: 43388 RVA: 0x004471F2 File Offset: 0x004453F2
		// (set) Token: 0x0600A97D RID: 43389 RVA: 0x004471FA File Offset: 0x004453FA
		[DataMember(Name = "version")]
		public string Version { get; set; }

		// Token: 0x1700336C RID: 13164
		// (get) Token: 0x0600A97E RID: 43390 RVA: 0x00447203 File Offset: 0x00445403
		// (set) Token: 0x0600A97F RID: 43391 RVA: 0x0044720B File Offset: 0x0044540B
		[DataMember(Name = "alias")]
		public string Alias { get; set; }

		// Token: 0x1700336D RID: 13165
		// (get) Token: 0x0600A980 RID: 43392 RVA: 0x00447214 File Offset: 0x00445414
		// (set) Token: 0x0600A981 RID: 43393 RVA: 0x0044721C File Offset: 0x0044541C
		[DataMember(Name = "preloadComponents")]
		public Guid[] PreloadComponents { get; set; }

		// Token: 0x1700336E RID: 13166
		// (get) Token: 0x0600A982 RID: 43394 RVA: 0x00447225 File Offset: 0x00445425
		// (set) Token: 0x0600A983 RID: 43395 RVA: 0x0044722D File Offset: 0x0044542D
		[DataMember(Name = "isInternal")]
		public bool IsInternal { get; set; }

		// Token: 0x1700336F RID: 13167
		// (get) Token: 0x0600A984 RID: 43396 RVA: 0x00447236 File Offset: 0x00445436
		// (set) Token: 0x0600A985 RID: 43397 RVA: 0x0044723E File Offset: 0x0044543E
		[DataMember(Name = "loaderConfig")]
		public SPClientSideComponentLoaderConfig LoaderConfig { get; set; }

		// Token: 0x17003370 RID: 13168
		// (get) Token: 0x0600A986 RID: 43398 RVA: 0x00447248 File Offset: 0x00445448
		internal virtual IEnumerable<string> ExternalUrlDomains
		{
			get
			{
				List<string> list = new List<string>();
				if (this.LoaderConfig != null)
				{
					if (this.LoaderConfig.InternalModuleBaseUrls != null)
					{
						list.AddRange(this.LoaderConfig.InternalModuleBaseUrls);
					}
					if (this.LoaderConfig.ScriptResources != null)
					{
						foreach (SPClientSideModuleConfig spclientSideModuleConfig in this.LoaderConfig.ScriptResources.Values)
						{
							if (spclientSideModuleConfig != null && spclientSideModuleConfig.Path is string)
							{
								string domainFromUrl = SPClientSideComponentManifest.GetDomainFromUrl((string)spclientSideModuleConfig.Path);
								if (!string.IsNullOrEmpty(domainFromUrl))
								{
									list.Add(domainFromUrl);
								}
							}
						}
					}
				}
				return list;
			}
		}

		// Token: 0x0600A987 RID: 43399 RVA: 0x0044730C File Offset: 0x0044550C
		internal static string GetDomainFromUrl(string fullUrl)
		{
			string text = string.Empty;
			Uri uri;
			if (Uri.TryCreate(fullUrl, UriKind.Absolute, out uri))
			{
				text = uri.GetLeftPart(UriPartial.Authority);
			}
			return text;
		}

		// Token: 0x0600A988 RID: 43400
		internal abstract SPClientSideComponentManifest DeepCopy();

		// Token: 0x0600A989 RID: 43401 RVA: 0x00447334 File Offset: 0x00445534
		protected override void DeepCopyInternal(SPClientSideComponentManifest deepCopy)
		{
			deepCopy.Version = this.Version;
			deepCopy.Alias = this.Alias;
			deepCopy.IsInternal = this.IsInternal;
			if (this.PreloadComponents != null)
			{
				deepCopy.PreloadComponents = new Guid[this.PreloadComponents.Length];
				this.PreloadComponents.CopyTo(deepCopy.PreloadComponents, 0);
			}
			if (this.LoaderConfig != null)
			{
				deepCopy.LoaderConfig = this.LoaderConfig.DeepCopy();
			}
			base.DeepCopyInternal(deepCopy);
		}
	}
}
