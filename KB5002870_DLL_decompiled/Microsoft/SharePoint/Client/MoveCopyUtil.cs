using System;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.MoveCopyUtil", ServerTypeId = "{c668c5ca-bbdd-435f-8008-502f3180cf20}")]
public static class MoveCopyUtil
{
	[Remote]
	public static void MoveFile(ClientRuntimeContext context, string srcUrl, string destUrl, bool overwrite, MoveCopyOptions options)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (srcUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("srcUrl");
			}
			if (srcUrl != null && !Uri.TryCreate(srcUrl, UriKind.Absolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("srcUrl");
			}
			if (destUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("destUrl");
			}
			if (destUrl != null && !Uri.TryCreate(destUrl, UriKind.Absolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("destUrl");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{c668c5ca-bbdd-435f-8008-502f3180cf20}", "MoveFile", new object[4] { srcUrl, destUrl, overwrite, options });
		context.AddQuery(val);
	}

	[Remote]
	public static void MoveFileByPath(ClientRuntimeContext context, ResourcePath srcPath, ResourcePath destPath, bool overwrite, MoveCopyOptions options)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (srcPath == null)
			{
				throw ClientUtility.CreateArgumentNullException("srcPath");
			}
			if (destPath == null)
			{
				throw ClientUtility.CreateArgumentNullException("destPath");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{c668c5ca-bbdd-435f-8008-502f3180cf20}", "MoveFileByPath", new object[4] { srcPath, destPath, overwrite, options });
		context.AddQuery(val);
	}

	[Remote]
	public static void CopyFile(ClientRuntimeContext context, string srcUrl, string destUrl, bool overwrite, MoveCopyOptions options)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (srcUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("srcUrl");
			}
			if (srcUrl != null && !Uri.TryCreate(srcUrl, UriKind.Absolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("srcUrl");
			}
			if (destUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("destUrl");
			}
			if (destUrl != null && !Uri.TryCreate(destUrl, UriKind.Absolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("destUrl");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{c668c5ca-bbdd-435f-8008-502f3180cf20}", "CopyFile", new object[4] { srcUrl, destUrl, overwrite, options });
		context.AddQuery(val);
	}

	[Remote]
	public static void CopyFileByPath(ClientRuntimeContext context, ResourcePath srcPath, ResourcePath destPath, bool overwrite, MoveCopyOptions options)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (srcPath == null)
			{
				throw ClientUtility.CreateArgumentNullException("srcPath");
			}
			if (destPath == null)
			{
				throw ClientUtility.CreateArgumentNullException("destPath");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{c668c5ca-bbdd-435f-8008-502f3180cf20}", "CopyFileByPath", new object[4] { srcPath, destPath, overwrite, options });
		context.AddQuery(val);
	}

	[Remote]
	public static void MoveFolder(ClientRuntimeContext context, string srcUrl, string destUrl, MoveCopyOptions options)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (srcUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("srcUrl");
			}
			if (srcUrl != null && !Uri.TryCreate(srcUrl, UriKind.Absolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("srcUrl");
			}
			if (destUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("destUrl");
			}
			if (destUrl != null && !Uri.TryCreate(destUrl, UriKind.Absolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("destUrl");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{c668c5ca-bbdd-435f-8008-502f3180cf20}", "MoveFolder", new object[3] { srcUrl, destUrl, options });
		context.AddQuery(val);
	}

	[Remote]
	public static void MoveFolderByPath(ClientRuntimeContext context, ResourcePath srcPath, ResourcePath destPath, MoveCopyOptions options)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (srcPath == null)
			{
				throw ClientUtility.CreateArgumentNullException("srcPath");
			}
			if (destPath == null)
			{
				throw ClientUtility.CreateArgumentNullException("destPath");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{c668c5ca-bbdd-435f-8008-502f3180cf20}", "MoveFolderByPath", new object[3] { srcPath, destPath, options });
		context.AddQuery(val);
	}

	[Remote]
	public static void CopyFolder(ClientRuntimeContext context, string srcUrl, string destUrl, MoveCopyOptions options)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (srcUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("srcUrl");
			}
			if (srcUrl != null && !Uri.TryCreate(srcUrl, UriKind.Absolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("srcUrl");
			}
			if (destUrl == null)
			{
				throw ClientUtility.CreateArgumentNullException("destUrl");
			}
			if (destUrl != null && !Uri.TryCreate(destUrl, UriKind.Absolute, out var _))
			{
				throw ClientUtility.CreateArgumentException("destUrl");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{c668c5ca-bbdd-435f-8008-502f3180cf20}", "CopyFolder", new object[3] { srcUrl, destUrl, options });
		context.AddQuery(val);
	}

	[Remote]
	public static void CopyFolderByPath(ClientRuntimeContext context, ResourcePath srcPath, ResourcePath destPath, MoveCopyOptions options)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.ValidateOnClient)
		{
			if (srcPath == null)
			{
				throw ClientUtility.CreateArgumentNullException("srcPath");
			}
			if (destPath == null)
			{
				throw ClientUtility.CreateArgumentNullException("destPath");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeStaticMethod(context, "{c668c5ca-bbdd-435f-8008-502f3180cf20}", "CopyFolderByPath", new object[3] { srcPath, destPath, options });
		context.AddQuery(val);
	}
}
