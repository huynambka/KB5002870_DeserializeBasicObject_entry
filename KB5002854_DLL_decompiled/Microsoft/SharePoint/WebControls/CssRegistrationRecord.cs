using System;
using System.Collections.Generic;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

internal sealed class CssRegistrationRecord : IComparable<CssRegistrationRecord>, IEquatable<CssRegistrationRecord>
{
	public string Id;

	public string CssReference;

	public string ConditionalExpression;

	public bool RevealToNonIE;

	public bool bDelayLoad;

	public string[] After;

	public Control Control;

	public bool? EnableTheming;

	private string m_CanonicalRef;

	public string CanonicalCssReference
	{
		get
		{
			if (m_CanonicalRef != null)
			{
				return m_CanonicalRef;
			}
			SPContext current = SPContext.Current;
			if (SPUrlUtility.IsUrlFull(CssReference))
			{
				m_CanonicalRef = CssReference;
			}
			else
			{
				try
				{
					m_CanonicalRef = CssLink.MakeCssUrl(current.Web, 0, CssReference, current.IsDesignTime);
				}
				catch (SPException)
				{
					return "";
				}
			}
			return m_CanonicalRef;
		}
	}

	public string ThemedCssReference
	{
		get
		{
			if (ThemingUtils.UseClientSideTheming(null))
			{
				return CanonicalCssReference;
			}
			return ThmxTheme.GetThemedCssReference(CanonicalCssReference, EnableTheming);
		}
	}

	public CssRegistrationRecord(Control control, string cssRef)
	{
		Control = control;
		CssReference = cssRef;
	}

	public CssRegistrationRecord(Control control, string cssRef, bool enableTheming)
	{
		Control = control;
		CssReference = cssRef;
		EnableTheming = enableTheming;
	}

	public CssRegistrationRecord(Control control, string cssRef, bool enableTheming, bool bDelayLoad)
		: this(control, cssRef, enableTheming)
	{
		this.bDelayLoad = bDelayLoad;
	}

	public CssRegistrationRecord(Control control, string cssReference, string conditionalExpression, bool revealToNonIE)
	{
		Control = control;
		CssReference = cssReference;
		ConditionalExpression = conditionalExpression;
		RevealToNonIE = revealToNonIE;
	}

	public CssRegistrationRecord(Control control, string cssReference, string conditionalExpression, bool revealToNonIE, string[] after)
	{
		Control = control;
		CssReference = cssReference;
		ConditionalExpression = conditionalExpression;
		RevealToNonIE = revealToNonIE;
		After = after;
	}

	internal static void UpdateThemableReferences(SPWeb web, IEnumerable<CssRegistrationRecord> references)
	{
		foreach (ThemingLocation themableStylesFolder in ThemingLocations.GetThemableStylesFolders(web, includeFileSystem: true, bAllLangsInSPSite: false, null))
		{
			string url = themableStylesFolder.Url;
			foreach (CssRegistrationRecord reference in references)
			{
				if (reference != null && !reference.EnableTheming.HasValue && reference.CanonicalCssReference.StartsWith(url, StringComparison.OrdinalIgnoreCase))
				{
					reference.EnableTheming = true;
				}
			}
		}
	}

	public int CompareTo(CssRegistrationRecord other)
	{
		int num = string.CompareOrdinal(CanonicalCssReference, other.CanonicalCssReference);
		if (num == 0)
		{
			num = string.CompareOrdinal(ConditionalExpression, other.ConditionalExpression);
			if (num == 0)
			{
				num = RevealToNonIE.CompareTo(other.RevealToNonIE);
			}
		}
		return num;
	}

	public bool Equals(CssRegistrationRecord other)
	{
		if (string.Equals(CanonicalCssReference, other.CanonicalCssReference, StringComparison.Ordinal) && string.Equals(ConditionalExpression, other.ConditionalExpression, StringComparison.Ordinal))
		{
			return RevealToNonIE.Equals(other.RevealToNonIE);
		}
		return false;
	}

	public bool HasSameConditionalGroupAs(CssRegistrationRecord other)
	{
		if (string.Equals(ConditionalExpression, other.ConditionalExpression, StringComparison.Ordinal))
		{
			return RevealToNonIE == other.RevealToNonIE;
		}
		return false;
	}
}
