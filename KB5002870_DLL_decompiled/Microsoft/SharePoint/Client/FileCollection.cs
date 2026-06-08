using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.FileCollection", ServerTypeId = "{d367b17c-170b-4691-a1e3-8bccf7686ce4}")]
public class FileCollection : ClientObjectCollection<File>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public FileCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public File GetByUrl(string url)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		Dictionary<string, File> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByUrl", out var value))
		{
			dictionary = (Dictionary<string, File>)value;
		}
		else
		{
			dictionary = new Dictionary<string, File>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByUrl"] = dictionary;
		}
		File value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(url, out value2))
		{
			return value2;
		}
		value2 = new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByUrl", new object[1] { url }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[url] = value2;
		}
		return value2;
	}

	[Remote]
	public File Add(FileCreationInformation parameters)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (parameters == null)
			{
				throw ClientUtility.CreateArgumentNullException("parameters");
			}
			if (parameters != null)
			{
				if (parameters.Url == null)
				{
					throw ClientUtility.CreateArgumentNullException("parameters.Url");
				}
				if (parameters.Url != null && !Uri.TryCreate(parameters.Url, UriKind.RelativeOrAbsolute, out var _))
				{
					throw ClientUtility.CreateArgumentException("parameters.Url");
				}
				if (parameters.Url != null && parameters.Url.Length < 1)
				{
					throw ClientUtility.CreateArgumentException("parameters.Url");
				}
			}
		}
		File file = new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)file).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)file).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)file);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)file);
		file.InitFromCreationInformation(parameters);
		return file;
	}

	[Remote]
	public File AddTemplateFile(string urlOfFile, TemplateFileType templateFileType)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (urlOfFile == null)
			{
				throw ClientUtility.CreateArgumentNullException("urlOfFile");
			}
			if (urlOfFile != null && urlOfFile.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("urlOfFile");
			}
			if (templateFileType != TemplateFileType.StandardPage && templateFileType != TemplateFileType.WikiPage && templateFileType != TemplateFileType.FormPage && templateFileType != TemplateFileType.ClientSidePage)
			{
				throw ClientUtility.CreateArgumentException("templateFileType");
			}
		}
		File file = new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddTemplateFile", new object[2] { urlOfFile, templateFileType }));
		((ClientObject)file).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)file).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)file);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)file);
		return file;
	}

	[Remote]
	public File AddUsingPath(ResourcePath path, FileCollectionAddParameters parameters, Stream contentStream)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && path == null)
		{
			throw ClientUtility.CreateArgumentNullException("path");
		}
		return new File(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddUsingPath", new object[3] { path, parameters, contentStream }));
	}
}
