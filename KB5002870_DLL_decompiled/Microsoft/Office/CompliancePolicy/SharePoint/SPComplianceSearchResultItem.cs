using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.CompliancePolicy.SharePoint;

internal class SPComplianceSearchResultItem
{
	private static readonly char[] multipleValuesSeparator = new char[1] { ';' };

	private string contextString;

	public Guid SiteId { get; private set; }

	public SPSite Site { get; internal set; }

	public Guid WebId { get; private set; }

	public SPWeb Web { get; internal set; }

	public Guid? ListId { get; private set; }

	public Guid? ListItemUniqueId { get; private set; }

	public long IndexDocId { get; private set; }

	public IEnumerable<ClientClassificationContext> ClassificationContexts
	{
		get
		{
			if (string.IsNullOrEmpty(contextString))
			{
				yield break;
			}
			string[] segments = contextString.Split(multipleValuesSeparator);
			if (segments == null || segments.Length == 0)
			{
				yield break;
			}
			StringBuilder buffer = new StringBuilder();
			for (int i = 0; i < segments.Length; i++)
			{
				buffer.Append(segments[i]);
				ClientClassificationContext contextObject = GetClassificationContext(buffer.ToString());
				if (contextObject != null)
				{
					buffer.Clear();
					yield return contextObject;
				}
				else
				{
					buffer.Append(multipleValuesSeparator);
				}
			}
		}
	}

	public IDictionary<string, object> Properties { get; private set; }

	public bool IsSPListItem
	{
		get
		{
			if (ListId.HasValue && !Guid.Empty.Equals(ListId.Value) && ListItemUniqueId.HasValue)
			{
				return !Guid.Empty.Equals(ListItemUniqueId.Value);
			}
			return false;
		}
	}

	internal SPComplianceSearchResultItem(IDictionary<string, object> searchResult)
	{
		if (searchResult == null)
		{
			throw new ArgumentNullException("searchResult");
		}
		Guid? guidProperty = GetGuidProperty(searchResult, "SiteID");
		if (!guidProperty.HasValue)
		{
			throw new InvalidOperationException("SiteID is not available in the current search result.");
		}
		Guid? guidProperty2 = GetGuidProperty(searchResult, "WebId");
		if (!guidProperty2.HasValue)
		{
			throw new InvalidOperationException("WebId is not available in the current search result. SiteId: " + guidProperty.Value.ToString("D"));
		}
		SiteId = guidProperty.Value;
		WebId = guidProperty2.Value;
		ListId = GetGuidProperty(searchResult, "ListID");
		ListItemUniqueId = GetGuidProperty(searchResult, "UniqueId");
		IndexDocId = GetInt64Property(searchResult, "DocId");
		Properties = searchResult;
		contextString = (searchResult.ContainsKey("ClassificationContext") ? (searchResult["ClassificationContext"] as string) : null);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "SPComplianceSearchResultItem [SiteId={0}, WebId={1}, ListId={2}, ListItemUniqueId={3}, IndexDocId = {4}]", SiteId, WebId, ListId, ListItemUniqueId, IndexDocId);
	}

	private static Guid? GetGuidProperty(IDictionary<string, object> propertySet, string propertyName)
	{
		if (propertySet.ContainsKey(propertyName))
		{
			object obj = propertySet[propertyName];
			if (obj != null)
			{
				if (obj is Guid)
				{
					return (Guid)obj;
				}
				if (Guid.TryParse(obj.ToString(), out var result))
				{
					return result;
				}
			}
		}
		return null;
	}

	private static long GetInt64Property(IDictionary<string, object> propertySet, string propertyName)
	{
		long result = 0L;
		if (propertySet.ContainsKey(propertyName))
		{
			object obj = propertySet[propertyName];
			if (obj != null)
			{
				if (obj is long)
				{
					return (long)obj;
				}
				if (long.TryParse(obj.ToString(), out result))
				{
					return result;
				}
			}
		}
		return 0L;
	}

	private ClientClassificationContext GetClassificationContext(string stringContext)
	{
		try
		{
			return new JavaScriptSerializer().Deserialize<ClientClassificationContext>(stringContext);
		}
		catch (ArgumentException ex)
		{
			ULS.SendExceptionTag(19792278u, ULSCat.msoulscat_DLC_Policy, ex, "Failed to deserialize classification context from classification context property of {0}.", this);
		}
		catch (InvalidOperationException ex2)
		{
			ULS.SendExceptionTag(19792279u, ULSCat.msoulscat_DLC_Policy, ex2, "Failed to deserialize classification context from classification context property of {0}.", this);
		}
		return null;
	}
}
