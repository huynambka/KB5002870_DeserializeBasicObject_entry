using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Management.Automation;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Security;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[Cmdlet("New", "SPEnterpriseSearchSecurityTrimmer", SupportsShouldProcess = true)]
internal sealed class NewSearchSecurityTrimmer : SPNewCmdletBase<SecurityTrimmer>
{
	private SearchServiceApplication _searchApp;

	[Parameter(Mandatory = true, Position = 0)]
	public int Id { get; set; }

	[Parameter(Mandatory = true)]
	public string TypeName { get; set; }

	[Parameter(Mandatory = false)]
	public string Properties { get; set; }

	[Parameter(Mandatory = true, ValueFromPipeline = true)]
	public SearchServiceApplicationPipeBind SearchApplication { get; set; }

	[Parameter(Mandatory = false)]
	public string RulePath { get; set; }

	protected override void InternalValidate()
	{
		_searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)SearchApplication).Read();
	}

	protected override SecurityTrimmer CreateDataObject()
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected O, but got Unknown
		PluggableSecurityTrimmerManager.Instance.SetSearchApplicationToUse(_searchApp);
		bool flag = false;
		try
		{
			flag = PluggableSecurityTrimmerManager.Instance.GetPluggableSecurityTrimmer(Id) != null;
		}
		catch (InvalidOperationException)
		{
		}
		catch (ArgumentException)
		{
		}
		if (flag)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)1372), new object[1] { "Id" }));
		}
		string properties = Properties;
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (properties != null)
		{
			string[] array = properties.Split(new char[1] { '~' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string name = array[i++];
				if (i < array.Length)
				{
					nameValueCollection[name] = array[i];
				}
			}
		}
		bool flag2 = false;
		Type type = Type.GetType(TypeName);
		if (type != null)
		{
			flag2 = typeof(ISecurityTrimmerPre).IsAssignableFrom(type);
		}
		CrawlRule val = null;
		if (!flag2)
		{
			Content val2 = new Content(_searchApp);
			foreach (CrawlRule crawlRule in val2.CrawlRules)
			{
				CrawlRule val3 = crawlRule;
				if (string.Equals(val3.Path, RulePath, StringComparison.OrdinalIgnoreCase))
				{
					val3.PluggableSecurityTrimmerId = Id;
					val3.Update();
					val = val3;
					break;
				}
			}
			if (val == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)3261), new object[1] { RulePath }));
			}
		}
		PluggableSecurityTrimmerManager.Instance.RegisterPluggableSecurityTrimmer(Id, TypeName, nameValueCollection, flag2);
		return new SecurityTrimmer(_searchApp, Id, TypeName, Properties, flag2, val);
	}
}
