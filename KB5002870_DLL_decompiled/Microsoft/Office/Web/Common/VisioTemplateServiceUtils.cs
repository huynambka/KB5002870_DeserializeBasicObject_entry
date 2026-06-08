using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Web.Common;

public class VisioTemplateServiceUtils : TemplateServiceUtils
{
	public static string FilterUnsupportedTemplates(string templateListJson, string origin)
	{
		Log.TraceTag(23667043u, (LogCategory)438, Log.Level.Info, "VisioTemplateServiceUtils.FilterUnsupportedTemplates: Entering");
		using MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(templateListJson));
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(List<TemplateAssetInfo>));
		List<TemplateAssetInfo> list = (List<TemplateAssetInfo>)dataContractJsonSerializer.ReadObject(stream);
		List<TemplateAssetInfo> list2 = list.Where((TemplateAssetInfo t) => t.RecsMod > 0 && t.TemplateBinaryUrl != null && !t.TemplateBinaryUrl.EndsWith(".vssx", StringComparison.OrdinalIgnoreCase)).ToList();
		list2.ForEach(delegate(TemplateAssetInfo t)
		{
			t.Title = Regex.Replace(t.Title, "_US$", "");
		});
		if (string.Equals(origin, "backstage", StringComparison.OrdinalIgnoreCase))
		{
			list2 = list2.Where((TemplateAssetInfo t) => t.Messages == null || t.Messages.WacVisioSample == null || !t.Messages.WacVisioSample.Equals("True", StringComparison.OrdinalIgnoreCase)).ToList();
		}
		Log.TraceTag(23667072u, (LogCategory)438, Log.Level.Info, "VisioTemplateServiceUtils.FilterUnsupportedTemplates: got from OMEX: {0}, filtered count  {1}", list.Count, list2.Count);
		dataContractJsonSerializer = new DataContractJsonSerializer(typeof(List<TemplateAssetInfo>));
		using MemoryStream memoryStream = new MemoryStream();
		dataContractJsonSerializer.WriteObject(memoryStream, list2);
		templateListJson = Encoding.UTF8.GetString(memoryStream.ToArray());
		return templateListJson;
	}
}
