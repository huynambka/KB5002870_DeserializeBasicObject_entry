using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal class ManifestElementProcessorBase
{
	private bool? shouldBeExported;

	internal DesignPackageContext Context { get; private set; }

	internal XElement Element { get; private set; }

	internal bool ShouldExpectAnyChild { get; set; }

	internal bool IsEveryChildExpected => ExpectedChildren.Length == 0;

	internal string[] ExpectedChildren { get; set; }

	internal List<ManifestElementProcessorBase> ChildProcessors { get; private set; }

	internal bool ShouldBeExported
	{
		get
		{
			DetermineManifestElementsToExport();
			return shouldBeExported.Value;
		}
		set
		{
			shouldBeExported = value;
		}
	}

	internal ManifestElementProcessorBase(DesignPackageContext context, XElement element)
	{
		Context = context;
		Element = element;
		ShouldExpectAnyChild = true;
		ExpectedChildren = new string[0];
		ChildProcessors = new List<ManifestElementProcessorBase>();
	}

	internal static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		return new ManifestElementProcessorBase(context, element);
	}

	protected void DetermineManifestElementsToExport()
	{
		if (shouldBeExported.HasValue)
		{
			return;
		}
		ShouldBeExported = ShouldNodeBeExported();
		if (ShouldBeExported && ShouldExpectAnyChild)
		{
			foreach (ManifestElementProcessorBase childProcessor in ChildProcessors)
			{
				childProcessor.DetermineManifestElementsToExport();
			}
			ShouldBeExported = HasAnyValidRequiredChildren();
		}
		ULS.SendTraceTag(1411211u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "[Design Package Export] Element {0} is validated. IsValid: {1}", DesignPackageUtilities.ConvertToStringForULS(Element), ShouldBeExported);
	}

	internal void TrimAndUpdateManifestTrees()
	{
		if (ShouldBeExported)
		{
			UpdateNodeForExport();
			{
				foreach (ManifestElementProcessorBase childProcessor in ChildProcessors)
				{
					childProcessor.TrimAndUpdateManifestTrees();
				}
				return;
			}
		}
		DeleteSelf();
		ULS.SendTraceTag(1411212u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "[Design Package Export] Element is deleted; {0}.", DesignPackageUtilities.ConvertToStringForULS(Element));
	}

	internal virtual IEnumerable<XElement> GetChildElements()
	{
		return Element.Elements();
	}

	internal bool IsChildExpected(XElement childElement)
	{
		if (IsEveryChildExpected)
		{
			return true;
		}
		bool result = false;
		string[] expectedChildren = ExpectedChildren;
		foreach (string localName in expectedChildren)
		{
			if (DesignPackageUtilities.HasLocalName(childElement, localName))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	internal virtual bool ShouldNodeBeExported()
	{
		return true;
	}

	protected virtual bool HasAnyValidRequiredChildren()
	{
		return ChildProcessors.Where((ManifestElementProcessorBase childProcessor) => childProcessor.ShouldBeExported).Any();
	}

	internal virtual void DeleteSelf()
	{
		Element.Remove();
	}

	protected virtual void UpdateNodeForExport()
	{
	}
}
