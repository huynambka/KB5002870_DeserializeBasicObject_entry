using System;
using System.Collections.Generic;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.TranslationServices;

internal static class WikiPageUtilities
{
	public static bool IsWikiPage(string fileName)
	{
		return fileName.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase);
	}

	public static List<byte[]> LoadWikiPage(SPFile input)
	{
		if (!(((SPItem)input.Item)["WikiField"] is string { Length: not 0 } text))
		{
			throw new InvalidOperationException(ResourceHelper.FormatString(LocStringId.InvalidInputFile, input.Name));
		}
		checked
		{
			MemoryStream memoryStream = new MemoryStream(text.Length + unchecked(text.Length / 2));
			using StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
			streamWriter.Write(text);
			streamWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return StreamUtil.LoadStreamIntoByteChunks(memoryStream);
		}
	}

	public static void SaveWikiPage(SPFile input, SPFile output, byte[] contentBytes, bool overwrite)
	{
		string text;
		using (StreamReader streamReader = new StreamReader(new MemoryStream(contentBytes), detectEncodingFromByteOrderMarks: true))
		{
			text = streamReader.ReadToEnd();
		}
		input.CopyTo(output.Url, overwrite);
		SPListItem item = output.Web.GetFile(output.Url).Item;
		((SPItem)item)["WikiField"] = text;
		item.UpdateOverwriteVersion();
	}

	public static int DownloadWikiPage(ClientContext context, File input, string output)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		ListItem listItemAllFields = input.ListItemAllFields;
		((ClientRuntimeContext)context).Load<ListItem>(listItemAllFields, new Expression<Func<ListItem, object>>[1]
		{
			(ListItem item) => item["WikiField"]
		});
		((ClientRuntimeContext)context).ExecuteQuery();
		if (!(listItemAllFields["WikiField"] is string { Length: not 0 } text))
		{
			throw new SPException(ResourceHelper.FormatString(LocStringId.InvalidInputFile, ".aspx"));
		}
		using StreamWriter streamWriter = new StreamWriter(output, append: false, Encoding.UTF8);
		streamWriter.Write(text);
		streamWriter.Flush();
		return checked((int)streamWriter.BaseStream.Length);
	}

	public static void UploadWikiPage(ClientContext context, File input, string output, string contentFile, bool overwrite)
	{
		string text;
		using (StreamReader streamReader = new StreamReader(contentFile, detectEncodingFromByteOrderMarks: true))
		{
			text = streamReader.ReadToEnd();
		}
		input.CopyTo(output, overwrite);
		ListItem listItemAllFields = context.Web.GetFileByServerRelativeUrl(output).ListItemAllFields;
		listItemAllFields["WikiField"] = text;
		listItemAllFields.Update();
		((ClientRuntimeContext)context).ExecuteQuery();
	}
}
