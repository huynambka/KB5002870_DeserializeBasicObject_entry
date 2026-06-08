using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("247B8E26-41E3-460f-9996-F174511341D5")]
public sealed class ClrAssembly : Assembly, IMajorObject, INamedComponent, IModelComponent, IComponent, IDisposable
{
	private const string TempAppDomainName = "temp";

	private ClrAssemblyBody Body => (ClrAssemblyBody)(object)((MajorObject)this).Body;

	[XmlArrayItem("File", typeof(ClrAssemblyFile))]
	[XmlArray]
	public ClrAssemblyFileCollection Files => Body.files;

	[LocalizedDescription("PropertyDescription_ClrAssembly_PermissionSet")]
	public PermissionSet PermissionSet
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return Body.permissionSet;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			Body.permissionSet = value;
		}
	}

	void IMajorObject.CreateBody()
	{
		((MajorObject)this).CreateBodyInternal();
	}

	internal override void CreateBodyInternal()
	{
		((MajorObject)this).body = (MajorObjectBody)(object)new ClrAssemblyBody(this);
	}

	protected internal override MajorObject Clone(bool forceBodyLoading)
	{
		MajorObject val = (MajorObject)(object)new ClrAssembly();
		((MajorObject)this).CopyTo(val, forceBodyLoading);
		return val;
	}

	protected internal override void CopyTo(MajorObject destination, bool forceBodyLoading)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (destination == null)
		{
			throw new ArgumentNullException("destination");
		}
		if (!(destination is ClrAssembly clrAssembly))
		{
			throw new ArgumentException(SR.Copy_InvalidDestination, "destination");
		}
		base.CopyTo(destination, forceBodyLoading);
		if (((MajorObject)this).IsLoaded || forceBodyLoading)
		{
			Files.CopyTo(clrAssembly.Files);
			clrAssembly.PermissionSet = PermissionSet;
		}
	}

	public ClrAssembly()
	{
	}

	public ClrAssembly(string name)
		: base(name)
	{
	}

	public ClrAssembly(string name, string id)
		: base(name, id)
	{
	}

	public ClrAssembly CopyTo(ClrAssembly obj)
	{
		((MajorObject)this).CopyTo((MajorObject)(object)obj, true);
		return obj;
	}

	public override Assembly Clone()
	{
		return CopyTo(new ClrAssembly());
	}

	public void LoadFiles(string mainFilePath, bool loadPdbs)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		if (mainFilePath == null)
		{
			throw new ArgumentNullException("mainFilePath");
		}
		if (!File.Exists(mainFilePath))
		{
			throw new FileNotFoundException(SR.ClrAssembly_AssemblyFileNotFound(mainFilePath), mainFilePath);
		}
		AppDomain appDomain = AppDomain.CreateDomain("temp");
		StringCollection stringCollection = new StringCollection();
		try
		{
			AssemblyReferencesHelper val = (AssemblyReferencesHelper)appDomain.CreateInstanceAndUnwrap(System.Reflection.Assembly.GetExecutingAssembly().FullName, typeof(AssemblyReferencesHelper).FullName);
			val.GetAssemblyReferences(mainFilePath, ref stringCollection);
		}
		finally
		{
			AppDomain.Unload(appDomain);
			appDomain = null;
		}
		ClrAssemblyFileCollection files = Files;
		files.Clear();
		int i = 0;
		for (int count = stringCollection.Count; i < count; i++)
		{
			string text = stringCollection[i];
			ClrAssemblyFile val2 = new ClrAssemblyFile(Path.GetFileName(text));
			val2.Type = (ClrAssemblyFileType)((i != 0) ? 1 : 0);
			val2.LoadData(text);
			files.Add(val2);
			if (loadPdbs)
			{
				string text2 = Path.GetFileNameWithoutExtension(text) + ".pdb";
				string text3 = Path.Combine(Path.GetDirectoryName(text), text2);
				if (File.Exists(text3))
				{
					val2 = new ClrAssemblyFile(text2, (ClrAssemblyFileType)2);
					val2.LoadData(text3);
					files.Add(val2);
				}
			}
		}
	}

	internal override bool IsSyntacticallyValidID(string newValue, Type type, out string error)
	{
		return Utils.IsSyntacticallyValidID(newValue, type, ref error);
	}

	internal override bool IsValidName(string newValue, Type type, ModelType modelType, int compatibilityLevel, NamedComponentCollection namedComponentCollection, out string error)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return Utils.IsValidName(newValue, type, modelType, compatibilityLevel, namedComponentCollection, ref error);
	}
}
