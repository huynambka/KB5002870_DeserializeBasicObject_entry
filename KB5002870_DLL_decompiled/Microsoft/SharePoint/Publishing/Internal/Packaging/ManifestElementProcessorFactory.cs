using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.SharePoint.Publishing.Internal.Packaging;

internal static class ManifestElementProcessorFactory
{
	private static object lockObject = new object();

	private static Dictionary<string, Func<DesignPackageContext, XElement, ManifestElementProcessorBase>> processorCreators = null;

	private static Dictionary<string, Func<DesignPackageContext, XElement, ManifestElementProcessorBase>> ProcessorCreators
	{
		get
		{
			if (processorCreators == null)
			{
				lock (lockObject)
				{
					if (processorCreators == null)
					{
						Initialize();
					}
				}
			}
			return processorCreators;
		}
	}

	private static void Initialize()
	{
		Dictionary<string, Func<DesignPackageContext, XElement, ManifestElementProcessorBase>> dictionary = new Dictionary<string, Func<DesignPackageContext, XElement, ManifestElementProcessorBase>>();
		dictionary.Add("Solution".ToUpperInvariant(), SolutionProcessor.Create);
		dictionary.Add("FeatureManifests".ToUpperInvariant(), FeatureManifestsProcessor.Create);
		dictionary.Add("FeatureManifest".ToUpperInvariant(), FeatureManifestProcessor.Create);
		dictionary.Add("Feature".ToUpperInvariant(), FeatureProcessor.Create);
		dictionary.Add("ElementManifests".ToUpperInvariant(), ElementManifestsProcessor.Create);
		dictionary.Add("ElementManifest".ToUpperInvariant(), ElementManifestProcessor.Create);
		dictionary.Add("ElementFile".ToUpperInvariant(), ElementFileProcessor.Create);
		dictionary.Add("Elements".ToUpperInvariant(), ElementsProcessor.Create);
		dictionary.Add("Module".ToUpperInvariant(), ModuleProcessor.Create);
		dictionary.Add("File".ToUpperInvariant(), FileProcessor.Create);
		dictionary.Add("Property".ToUpperInvariant(), PropertyProcessor.Create);
		dictionary.Add("PropertyBag".ToUpperInvariant(), PropertyBagProcessor.Create);
		dictionary.Add("ListInstance".ToUpperInvariant(), ListInstanceProcessor.Create);
		dictionary.Add("Data".ToUpperInvariant(), DataProcessor.Create);
		dictionary.Add("Rows".ToUpperInvariant(), RowsProcessor.Create);
		dictionary.Add("Row".ToUpperInvariant(), RowProcessor.Create);
		dictionary.Add("Field".ToUpperInvariant(), FieldProcessor.Create);
		dictionary.Add("ContentType".ToUpperInvariant(), ContentTypeProcessor.Create);
		dictionary.Add("FieldRefs".ToUpperInvariant(), FieldRefsProcessor.Create);
		dictionary.Add("FieldRef".ToUpperInvariant(), FieldRefProcessor.Create);
		processorCreators = dictionary;
	}

	internal static ManifestElementProcessorBase CreateProcessorTree(DesignPackageContext context, string solutionManifestFilePath)
	{
		XElement element = DesignPackageUtilities.LoadAsXElement(solutionManifestFilePath);
		return CreateProcessorTree(context, element);
	}

	private static ManifestElementProcessorBase CreateProcessorTree(DesignPackageContext context, XElement element)
	{
		string text = DesignPackageUtilities.ConvertToStringForULS(element);
		ULS.SendTraceTag(1411158u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "[Design Package Export] Creating processor for element {0}", text);
		ManifestElementProcessorBase manifestElementProcessorBase = Create(context, element);
		ULS.SendTraceTag(1411159u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "[Design Package Export] Created processor for element {0} of type {1}", text, manifestElementProcessorBase.GetType().ToString());
		IEnumerable<XElement> childElements = manifestElementProcessorBase.GetChildElements();
		foreach (XElement item in childElements)
		{
			if (manifestElementProcessorBase.IsChildExpected(item))
			{
				manifestElementProcessorBase.ChildProcessors.Add(CreateProcessorTree(context, item));
				continue;
			}
			string text2 = DesignPackageUtilities.ConvertToStringForULS(item);
			ULS.SendTraceTag(1411160u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "[Design Package Export] Unexpected child element {0}. Creating UnknownManifestElementProcessor", text2);
			manifestElementProcessorBase.ChildProcessors.Add(UnknownManifestElementProcessor.Create(context, item));
		}
		return manifestElementProcessorBase;
	}

	private static ManifestElementProcessorBase Create(DesignPackageContext context, XElement element)
	{
		string key = element.Name.LocalName.ToUpperInvariant();
		if (ProcessorCreators.ContainsKey(key))
		{
			Func<DesignPackageContext, XElement, ManifestElementProcessorBase> func = ProcessorCreators[key];
			return func(context, element);
		}
		return ValidManifestElementProcessor.Create(context, element);
	}
}
