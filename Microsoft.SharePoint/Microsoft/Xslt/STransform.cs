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

namespace Microsoft.Xslt
{
	// Token: 0x02002F4C RID: 12108
	[Serializable]
	internal class STransform : MethodCollection, ISerializable
	{
		// Token: 0x0601D5C0 RID: 120256 RVA: 0x00A10730 File Offset: 0x00A0E930
		private static ModuleBuilder CreateModuleBuilder()
		{
			AssemblyName assemblyName = new AssemblyName();
			assemblyName.Name = "STransform";
			AssemblyBuilder assemblyBuilder = AppDomain.CurrentDomain.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
			ConstructorInfo constructor = typeof(SecurityTransparentAttribute).GetConstructor(Type.EmptyTypes);
			assemblyBuilder.SetCustomAttribute(new CustomAttributeBuilder(constructor, new object[0]));
			ConstructorInfo constructor2 = typeof(GeneratedCodeAttribute).GetConstructor(new Type[]
			{
				typeof(string),
				typeof(string)
			});
			assemblyBuilder.SetCustomAttribute(new CustomAttributeBuilder(constructor2, new object[] { "Microsoft.Xslt.Compiler", "2.0.0.0" }));
			return assemblyBuilder.DefineDynamicModule(assemblyName.Name);
		}

		// Token: 0x0601D5C1 RID: 120257 RVA: 0x00A107EC File Offset: 0x00A0E9EC
		public STransform(Type compiledStylesheet)
			: this(compiledStylesheet, Guid.Empty, null)
		{
		}

		// Token: 0x0601D5C2 RID: 120258 RVA: 0x00A107FB File Offset: 0x00A0E9FB
		public STransform(XmlReader reader, XsltSettings xsltSettings, XmlResolver xmlResolver)
			: this(STransform.CompileToType(reader, xsltSettings, xmlResolver), Guid.Empty, null)
		{
		}

		// Token: 0x0601D5C3 RID: 120259 RVA: 0x00A10811 File Offset: 0x00A0EA11
		public static STransform CreateBaseTransform(Type compiledStylesheet, Guid guid)
		{
			STransform.CheckGuid(guid);
			return new STransform(compiledStylesheet, guid, null);
		}

		// Token: 0x0601D5C4 RID: 120260 RVA: 0x00A10821 File Offset: 0x00A0EA21
		public static STransform CreateBaseTransform(XmlReader reader, XsltSettings xsltSettings, XmlResolver xmlResolver, Guid guid)
		{
			STransform.CheckGuid(guid);
			return new STransform(STransform.CompileToType(reader, xsltSettings, xmlResolver), guid, null);
		}

		// Token: 0x0601D5C5 RID: 120261 RVA: 0x00A10838 File Offset: 0x00A0EA38
		public static void CheckGuid(Guid guid)
		{
			if (guid == Guid.Empty)
			{
				throw new ArgumentException("Base transform must have a non-empty Guid.", "guid");
			}
		}

		// Token: 0x0601D5C6 RID: 120262 RVA: 0x00A10858 File Offset: 0x00A0EA58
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
			return new STransform(STransform.CompileToType(reader, xsltSettings, xmlResolver), Guid.Empty, baseTransform, baseViewID, templateType, viewStyleID);
		}

		// Token: 0x0601D5C7 RID: 120263 RVA: 0x00A108B0 File Offset: 0x00A0EAB0
		private STransform(Type type, Guid guid, STransform baseTransform)
			: this(type, guid, baseTransform, null, null, null)
		{
		}

		// Token: 0x0601D5C8 RID: 120264 RVA: 0x00A108C0 File Offset: 0x00A0EAC0
		private STransform(Type type, Guid guid, STransform baseTransform, string baseViewID, string templateType, string viewStyleID)
			: base(STransform.GetEntryPoint(type), guid, baseTransform, baseViewID, templateType, viewStyleID)
		{
			BindingFlags bindingFlags = BindingFlags.Static | BindingFlags.NonPublic;
			this.data = (byte[])type.GetField("staticData", bindingFlags).GetValue(null);
			this.ebTypes = (Type[])type.GetField("ebTypes", bindingFlags).GetValue(null);
		}

		// Token: 0x0601D5C9 RID: 120265 RVA: 0x00A10920 File Offset: 0x00A0EB20
		private static Type CompileToType(XmlReader reader, XsltSettings xsltSettings, XmlResolver xmlResolver)
		{
			Interlocked.Increment(ref STransform.typeId);
			TypeBuilder typeBuilder = STransform.modBldr.DefineType("CompiledStylesheet" + STransform.typeId, TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.Sealed | TypeAttributes.BeforeFieldInit);
			string text = (xsltSettings.EnableScript ? Path.GetTempFileName() : null);
			CompilerErrorCollection compilerErrorCollection = XslCompiledTransform.CompileToType(reader, xsltSettings, xmlResolver, false, typeBuilder, text);
			foreach (object obj in compilerErrorCollection)
			{
				CompilerError compilerError = (CompilerError)obj;
				if (!compilerError.IsWarning)
				{
					throw new Exception(compilerError.ToString());
				}
			}
			return typeBuilder;
		}

		// Token: 0x0601D5CA RID: 120266 RVA: 0x00A109D8 File Offset: 0x00A0EBD8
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
			return new MethodInfo[] { method };
		}

		// Token: 0x0601D5CB RID: 120267 RVA: 0x00A10A4C File Offset: 0x00A0EC4C
		public XslCompiledTransform GetCompiledTransform()
		{
			if (this.transform == null)
			{
				XslCompiledTransform xslCompiledTransform = new XslCompiledTransform();
				xslCompiledTransform.Load(base.GetMethodInfo(0), this.data, this.ebTypes);
				Thread.MemoryBarrier();
				this.transform = xslCompiledTransform;
			}
			return this.transform;
		}

		// Token: 0x0601D5CC RID: 120268 RVA: 0x00A10A94 File Offset: 0x00A0EC94
		private STransform(SerializationInfo info, StreamingContext context, SerializationReader reader)
			: base(info, context, reader)
		{
			this.data = reader.ReadByteArray();
			if (reader.ReadBoolean())
			{
				this.ebTypes = (Type[])info.GetValue("E", typeof(Type[]));
			}
			if (!reader.EndOfStream())
			{
				throw new FormatException("Unread data left in the stream.");
			}
		}

		// Token: 0x0601D5CD RID: 120269 RVA: 0x00A10AF1 File Offset: 0x00A0ECF1
		private STransform(SerializationInfo info, StreamingContext context)
			: this(info, context, new SerializationReader(info, 19521))
		{
		}

		// Token: 0x0601D5CE RID: 120270 RVA: 0x00A10B08 File Offset: 0x00A0ED08
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			SerializationWriter serializationWriter = new SerializationWriter(19521);
			base.GetObjectData(info, context, serializationWriter);
			serializationWriter.WriteByteArray(this.data);
			serializationWriter.Write(this.ebTypes != null);
			serializationWriter.Flush(info);
			if (this.ebTypes != null)
			{
				info.AddValue("E", this.ebTypes, typeof(Type[]));
			}
		}

		// Token: 0x040189F3 RID: 100851
		private static readonly ModuleBuilder modBldr = STransform.CreateModuleBuilder();

		// Token: 0x040189F4 RID: 100852
		private static int typeId;

		// Token: 0x040189F5 RID: 100853
		private byte[] data;

		// Token: 0x040189F6 RID: 100854
		private Type[] ebTypes;

		// Token: 0x040189F7 RID: 100855
		[NonSerialized]
		private XslCompiledTransform transform;
	}
}
