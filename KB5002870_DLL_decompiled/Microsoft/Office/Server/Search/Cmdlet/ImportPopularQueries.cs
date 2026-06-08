using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Management.Automation;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Query;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("Import", "SPEnterpriseSearchPopularQueries", SupportsShouldProcess = true)]
internal sealed class ImportPopularQueries : SPCmdlet
{
	private SearchServiceApplicationProxy searchAppProxy;

	private int importBatchSize = 10000;

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationProxyPipeBind SearchApplicationProxy { get; set; }

	[Parameter(Mandatory = true)]
	public Source ResultSource { get; set; }

	[Parameter(Mandatory = true)]
	public SPWeb Web { get; set; }

	[Parameter(Mandatory = false)]
	public string Filename { get; set; }

	protected override void InternalValidate()
	{
		searchAppProxy = ((SPCmdletPipeBind<SearchServiceApplicationProxy>)SearchApplicationProxy).Read();
	}

	protected override void InternalProcessRecord()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		Directory.SetCurrentDirectory(((PSCmdlet)this).SessionState.Path.CurrentFileSystemLocation.Path);
		List<PopularQuery> list = new List<PopularQuery>();
		SearchObjectOwner val = new SearchObjectOwner((SearchObjectLevel)0, Web);
		int num = 0;
		if (!string.IsNullOrEmpty(Filename))
		{
			int num2 = 1;
			using StreamReader streamReader = new StreamReader(File.Open(Filename, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
			string text;
			while ((text = streamReader.ReadLine()) != null)
			{
				List<string> list2 = SearchAdminUtils.ParseCSVLine(text);
				if (list2 == null || list2.Count != 4)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)6573), new object[2] { num2, text }));
				}
				PopularQuery val2 = new PopularQuery();
				try
				{
					val2.QueryText = list2[0];
					DataVerification.ThrowIfInvalidString(val2.QueryText, "Query", (StringRestrictions)7, 1024);
					val2.QueryCount = int.Parse(list2[1], CultureInfo.InvariantCulture);
					val2.ClickCount = int.Parse(list2[2], CultureInfo.InvariantCulture);
					val2.LCID = int.Parse(list2[3], CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)6573), new object[2] { num2, text }));
				}
				list.Add(val2);
				if (list.Count >= importBatchSize)
				{
					num = ImportBatch(list, val, ResultSource, num);
					if (num < 0)
					{
						throw new InvalidOperationException(string.Format(StringResourceManager.GetString((LocStringId)6574), ((SPPersistedObject)searchAppProxy).Name));
					}
					list.Clear();
				}
				num2++;
			}
			if (list.Count > 0)
			{
				num = ImportBatch(list, val, ResultSource, num);
				if (num < 0)
				{
					throw new InvalidOperationException(string.Format(StringResourceManager.GetString((LocStringId)6574), ((SPPersistedObject)searchAppProxy).Name));
				}
				list.Clear();
			}
		}
		num = searchAppProxy.ImportPopularQueries(val, ResultSource.GetSourceRecord(), (List<PopularQuery>)null, num);
		if (num < 0)
		{
			throw new InvalidOperationException(string.Format(StringResourceManager.GetString((LocStringId)6574), ((SPPersistedObject)searchAppProxy).Name));
		}
	}

	private int ImportBatch(List<PopularQuery> popularQueries, SearchObjectOwner owner, Source resultSource, int ownerVolume)
	{
		if (popularQueries.Count == 0)
		{
			return ownerVolume;
		}
		bool flag = false;
		try
		{
			ULS.SendTraceTag(2484369u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ImportPopularQueries. Import batch '{0}'", popularQueries.Count);
			ownerVolume = searchAppProxy.ImportPopularQueries(owner, ResultSource.GetSourceRecord(), popularQueries, ownerVolume);
		}
		catch (TimeoutException ex)
		{
			ULS.SendTraceTag(2484370u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ImportPopularQueries--Exception: {0}", ex.ToString());
			flag = true;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2484371u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "ImportPopularQueries--Exception: {0}", ex2.ToString());
			flag = true;
		}
		if (flag)
		{
			if (popularQueries.Count <= 1)
			{
				throw new InvalidOperationException("Import takes too long to complete. Please try later.");
			}
			int num = popularQueries.Count / 2;
			List<PopularQuery> range = popularQueries.GetRange(0, num);
			ownerVolume = ImportBatch(range, owner, resultSource, ownerVolume);
			range = popularQueries.GetRange(num, popularQueries.Count - num);
			ownerVolume = ImportBatch(range, owner, resultSource, ownerVolume);
		}
		return ownerVolume;
	}
}
