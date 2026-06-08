using System;
using System.CodeDom.Compiler;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using System.Xml.Xsl;

namespace Microsoft.Xslt;

[Serializable]
internal class STransform : MethodCollection, ISerializable
{
	private static readonly ModuleBuilder modBldr = CreateModuleBuilder();

	private static int typeId;

	private byte[] data;

	private Type[] ebTypes;

	[NonSerialized]
	private XslCompiledTransform transform;

	private static ModuleBuilder CreateModuleBuilder()
	{
		AssemblyName assemblyName = new AssemblyName();
		assemblyName.Name = "STransform";
		AssemblyBuilder assemblyBuilder = AppDomain.CurrentDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
		ConstructorInfo constructor = typeof(SecurityTransparentAttribute).GetConstructor(Type.EmptyTypes);
		assemblyBuilder.SetCustomAttribute(new CustomAttributeBuilder(constructor, new object[0]));
		ConstructorInfo constructor2 = typeof(GeneratedCodeAttribute).GetConstructor(new Type[2]
		{
			typeof(string),
			typeof(string)
		});
		assemblyBuilder.SetCustomAttribute(new CustomAttributeBuilder(constructor2, new object[2] { "Microsoft.Xslt.Compiler", "2.0.0.0" }));
		return assemblyBuilder.DefineDynamicModule(assemblyName.Name);
	}

	public STransform(Type compiledStylesheet)
		: this(compiledStylesheet, Guid.Empty, null)
	{
	}

	public STransform(XmlReader reader, XsltSettings xsltSettings, XmlResolver xmlResolver)
		: this(CompileToType(reader, xsltSettings, xmlResolver), Guid.Empty, null)
	{
	}

	public static STransform CreateBaseTransform(Type compiledStylesheet, Guid guid)
	{
		CheckGuid(guid);
		return new STransform(compiledStylesheet, guid, null);
	}

	public static STransform CreateBaseTransform(XmlReader reader, XsltSettings xsltSettings, XmlResolver xmlResolver, Guid guid)
	{
		CheckGuid(guid);
		return new STransform(CompileToType(reader, xsltSettings, xmlResolver), guid, null);
	}

	public static void CheckGuid(Guid guid)
	{
		if (guid == Guid.Empty)
		{
			throw new ArgumentException("Base transform must have a non-empty Guid.", "guid");
		}
	}

	public static STransform CreateDeltaTransform(string baseViewID, string templateType, string viewStyleID, XmlReader reader, XsltSettings xsltSettings, XmlResolver xmlResolver, STransform baseTransform)
	{
		if (baseTransform == null)
		{
			throw new ArgumentNullException("baseTransform");
		}
		if (baseTransform.Guid == Guid.Empty)
		{
			throw new ArgumentException("Base transform must be created using the CreateBaseTransform method.", "baseTransform");
		}
		return new STransform(CompileToType(reader, xsltSettings, xmlResolver), Guid.Empty, baseTransform, baseViewID, templateType, viewStyleID);
	}

	private STransform(Type type, Guid guid, STransform baseTransform)
		: this(type, guid, baseTransform, null, null, null)
	{
	}

	private STransform(Type type, Guid guid, STransform baseTransform, string baseViewID, string templateType, string viewStyleID)
		: base(GetEntryPoint(type), guid, baseTransform, baseViewID, templateType, viewStyleID)
	{
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.NonPublic;
		data = (byte[])type.GetField("staticData", bindingAttr).GetValue(null);
		ebTypes = (Type[])type.GetField("ebTypes", bindingAttr).GetValue(null);
	}

	private static Type CompileToType(XmlReader reader, XsltSettings xsltSettings, XmlResolver xmlResolver)
	{
		Interlocked.Increment(ref typeId);
		TypeBuilder typeBuilder = modBldr.DefineType("CompiledStylesheet" + typeId, TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed | TypeAttributes.BeforeFieldInit);
		string scriptAssemblyPath = (xsltSettings.EnableScript ? Path.GetTempFileName() : null);
		CompilerErrorCollection compilerErrorCollection = XslCompiledTransform.CompileToType(reader, xsltSettings, xmlResolver, debug: false, typeBuilder, scriptAssemblyPath);
		foreach (CompilerError item in compilerErrorCollection)
		{
			if (!item.IsWarning)
			{
				throw new Exception(item.ToString());
			}
		}
		return typeBuilder;
	}

	private static MethodInfo[] GetEntryPoint(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("compiledStylesheet");
		}
		if (!type.IsAbstract || !type.IsSealed)
		{
			throw new ArgumentException("The compiled stylesheet type must be static.", "compiledStylesheet");
		}
		MethodInfo method = type.GetMethod("Execute", BindingFlags.Static | BindingFlags.NonPublic);
		if (method == null)
		{
			throw new ArgumentException("Execute method was not found in the compiled stylesheet class.", "compiledStylesheet");
		}
		return new MethodInfo[1] { method };
	}

	public XslCompiledTransform GetCompiledTransform()
	{
		if (transform == null)
		{
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
			xslCompiledTransform.Load(GetMethodInfo(0), data, ebTypes);
			Thread.MemoryBarrier();
			transform = xslCompiledTransform;
		}
		return transform;
	}

	private STransform(SerializationInfo info, StreamingContext context, SerializationReader reader)
		: base(info, context, reader)
	{
		data = reader.ReadByteArray();
		if (reader.ReadBoolean())
		{
			ebTypes = (Type[])info.GetValue("E", typeof(Type[]));
		}
		if (!reader.EndOfStream())
		{
			throw new FormatException("Unread data left in the stream.");
		}
	}

	private STransform(SerializationInfo info, StreamingContext context)
		: this(info, context, new SerializationReader(info, 19521))
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		SerializationWriter serializationWriter = new SerializationWriter(19521);
		GetObjectData(info, context, serializationWriter);
		serializationWriter.WriteByteArray(data);
		serializationWriter.Write(ebTypes != null);
		serializationWriter.Flush(info);
		if (ebTypes != null)
		{
			info.AddValue("E", ebTypes, typeof(Type[]));
		}
	}
}
