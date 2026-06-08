using System;
using System.Collections.Generic;
using System.Globalization;
using System.Management.Automation;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchCrawlContentSource", SupportsShouldProcess = true)]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal sealed class NewSearchCrawlContentSource : SPNewCmdletBase<ContentSource>
{
	private SearchServiceApplication searchApp;

	private Type contentSourceType = typeof(CustomContentSource);

	private SPServiceApplicationProxyGroup bdcServiceApplicationProxyGroup;

	[Parameter(Mandatory = true, Position = 0)]
	public string Name { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Alias(new string[] { "t" })]
	[Parameter(Mandatory = true)]
	public ContentSourceType Type { get; set; }

	[Parameter(Mandatory = false)]
	public string Tag { get; set; }

	[Alias(new string[] { "s" })]
	[Parameter(Mandatory = false)]
	public string StartAddresses { get; set; }

	[Alias(new string[] { "p" })]
	[Parameter(Mandatory = false)]
	public CrawlPriority? CrawlPriority { get; set; }

	[Parameter(Mandatory = false)]
	public HttpVersion? HttpProtocol { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaxPageEnumerationDepth { get; set; }

	[Parameter(Mandatory = false)]
	public int? MaxSiteEnumerationDepth { get; set; }

	[Parameter(Mandatory = false)]
	public SharePointCrawlBehavior? SharePointCrawlBehavior { get; set; }

	[Parameter(Mandatory = false)]
	public SPServiceApplicationProxyGroupPipeBind BDCApplicationProxyGroup { get; set; }

	[Parameter(Mandatory = false)]
	public string[] LOBSystemSet { get; set; }

	[Parameter(Mandatory = false)]
	public string CustomProtocol { get; set; }

	protected override void InternalValidate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Invalid comparison between Unknown and I4
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Invalid comparison between Unknown and I4
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Invalid comparison between Unknown and I4
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Invalid comparison between Unknown and I4
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
		if ((int)Type == 9)
		{
			contentSourceType = typeof(WebContentSource);
		}
		else if ((int)Type == 7)
		{
			contentSourceType = typeof(SharePointContentSource);
		}
		else if ((int)Type == 3)
		{
			contentSourceType = typeof(CustomContentSource);
		}
		else if ((int)Type == 6)
		{
			contentSourceType = typeof(LotusNotesContentSource);
		}
		else if ((int)Type == 5)
		{
			contentSourceType = typeof(FileShareContentSource);
		}
		else if ((int)Type == 4)
		{
			contentSourceType = typeof(ExchangePublicFolderContentSource);
		}
		else if ((int)Type == 8)
		{
			contentSourceType = typeof(TopicPagesContentSource);
		}
		else if ((int)Type == 0)
		{
			contentSourceType = typeof(BusinessDataContentSource);
		}
		else
		{
			if ((int)Type != 2)
			{
				string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2078), new object[1] { Type });
				throw new ArgumentException(message);
			}
			contentSourceType = typeof(CustomConnectorContentSource);
		}
		if (BDCApplicationProxyGroup != null)
		{
			bdcServiceApplicationProxyGroup = BDCApplicationProxyGroup.Read();
			if ((SPPersistedObject)(object)bdcServiceApplicationProxyGroup == (SPPersistedObject)null)
			{
				string message2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)3253), new object[1] { ((SPPersistedObject)BDCApplicationProxyGroup.Read()).Name });
				throw new ArgumentException(message2);
			}
		}
	}

	protected override ContentSource CreateDataObject()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		Content val = new Content(searchApp);
		ContentSourceCollection contentSources = val.ContentSources;
		ContentSource val2 = ((!SharePointCrawlBehavior.HasValue) ? contentSources.Create(contentSourceType, Name) : contentSources.Create(contentSourceType, SharePointCrawlBehavior.Value, Name));
		try
		{
			if (!string.IsNullOrEmpty(Tag))
			{
				val2.Tag = Tag;
			}
			if (!string.IsNullOrEmpty(StartAddresses) && contentSourceType == typeof(CustomConnectorContentSource))
			{
				if (string.IsNullOrEmpty(CustomProtocol))
				{
					throw new ArgumentNullException("CustomProtocol");
				}
				string text = SearchAdminUtils.GetStringProperty(searchApp, "ConnectorFramework_RegisteredProtocols");
				if (string.IsNullOrEmpty(text))
				{
					text = "";
				}
				if (!text.Contains(CustomProtocol))
				{
					throw new ArgumentOutOfRangeException("CustomProtocol");
				}
				string[] array = StartAddresses.Split(',');
				new List<Uri>();
				string[] array2 = array;
				foreach (string uriString in array2)
				{
					Uri uri = new Uri(uriString);
					if (string.Compare(uri.Scheme, CustomProtocol, StringComparison.OrdinalIgnoreCase) != 0)
					{
						string message = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)3093), new object[1] { uri });
						throw new ArgumentException(message);
					}
				}
			}
			if (!string.IsNullOrEmpty(StartAddresses) && contentSourceType != typeof(ExchangePublicFolderContentSource))
			{
				string[] array3 = StartAddresses.Split(',');
				List<Uri> list = new List<Uri>();
				string[] array4 = array3;
				foreach (string uriString2 in array4)
				{
					list.Add(new Uri(uriString2));
				}
				val2.StartAddresses.Set(list.ToArray());
			}
			if (CrawlPriority.HasValue)
			{
				val2.CrawlPriority = CrawlPriority.Value;
			}
			if (HttpProtocol.HasValue)
			{
				val2.HttpProtocol = HttpProtocol.Value;
			}
			WebContentSource val3 = (WebContentSource)(object)((val2 is WebContentSource) ? val2 : null);
			if (val3 != null)
			{
				if (MaxPageEnumerationDepth.HasValue)
				{
					val3.MaxPageEnumerationDepth = MaxPageEnumerationDepth.Value;
				}
				if (MaxSiteEnumerationDepth.HasValue)
				{
					val3.MaxSiteEnumerationDepth = MaxSiteEnumerationDepth.Value;
				}
			}
			CustomContentSource val4 = (CustomContentSource)(object)((val2 is CustomContentSource) ? val2 : null);
			if (val4 != null)
			{
				if (MaxPageEnumerationDepth.HasValue)
				{
					val4.MaxPageEnumerationDepth = MaxPageEnumerationDepth.Value;
				}
				if (MaxSiteEnumerationDepth.HasValue)
				{
					val4.MaxSiteEnumerationDepth = MaxSiteEnumerationDepth.Value;
				}
			}
			BusinessDataContentSource val5 = (BusinessDataContentSource)(object)((val2 is BusinessDataContentSource) ? val2 : null);
			if (val5 != null && (SPPersistedObject)(object)bdcServiceApplicationProxyGroup != (SPPersistedObject)null)
			{
				string text2 = ((SPPersistedObject)bdcServiceApplicationProxyGroup).Name;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = "Default";
				}
				if (LOBSystemSet != null)
				{
					for (int k = 0; k < LOBSystemSet.Length; k += 2)
					{
						if (k == LOBSystemSet.Length - 1)
						{
							string message2 = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)3252), new object[1] { LOBSystemSet[k] });
							throw new ArgumentException(message2);
						}
						string text3 = LOBSystemSet[k];
						string text4 = LOBSystemSet[k + 1];
						Uri uri2 = BusinessDataContentSource.ConstructStartAddress(text2, Guid.Empty, text3, text4);
						((ContentSource)val5).StartAddresses.Add(uri2);
					}
				}
				else
				{
					Uri uri3 = BusinessDataContentSource.ConstructStartAddress(text2, Guid.Empty);
					((ContentSource)val5).StartAddresses.Add(uri3);
				}
			}
			ExchangePublicFolderContentSource val6 = (ExchangePublicFolderContentSource)(object)((val2 is ExchangePublicFolderContentSource) ? val2 : null);
			if (val6 != null && !string.IsNullOrEmpty(StartAddresses))
			{
				string[] array5 = StartAddresses.Split(',');
				List<Uri> list2 = new List<Uri>();
				string[] array6 = array5;
				foreach (string text5 in array6)
				{
					string uriString3 = ExchangePublicFolderContentSource.ConstructExchangeStartAddress(text5);
					list2.Add(new Uri(uriString3));
				}
				if (val2.StartAddresses != null)
				{
					val2.StartAddresses.Set(list2.ToArray());
				}
			}
			ContentSource dataObject = base.DataObject;
			TopicPagesContentSource val7 = (TopicPagesContentSource)(object)((dataObject is TopicPagesContentSource) ? dataObject : null);
			if (val7 != null && !string.IsNullOrEmpty(StartAddresses))
			{
				string[] array7 = StartAddresses.Split(',');
				List<Uri> list3 = new List<Uri>();
				string[] array8 = array7;
				foreach (string text6 in array8)
				{
					string empty = string.Empty;
					try
					{
						empty = TopicPagesContentSource.ConstructTopicPagesStartAddress(text6);
						list3.Add(new Uri(empty));
					}
					catch (ArgumentOutOfRangeException)
					{
					}
				}
				if (((ContentSource)val7).StartAddresses != null && list3.Count != 0)
				{
					((ContentSource)val7).StartAddresses.Set(list3.ToArray());
				}
			}
			val2.Update();
			return val2;
		}
		catch
		{
			val2.Delete();
			throw;
		}
	}
}
