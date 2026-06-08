using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy;

public static class CommonUtility
{
	public static string ObjectToString(object valueToConvert)
	{
		string empty = string.Empty;
		if (valueToConvert != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (StringWriter textWriter = new StringWriter(stringBuilder, CultureInfo.InvariantCulture))
			{
				new XmlSerializer(valueToConvert.GetType()).Serialize(textWriter, valueToConvert);
			}
			return stringBuilder.ToString();
		}
		return empty;
	}

	public static T StringToObject<T>(string str)
	{
		T result = default(T);
		if (!string.IsNullOrWhiteSpace(str))
		{
			using (StringReader input = new StringReader(str))
			{
				return (T)new XmlSerializer(typeof(T)).Deserialize(XmlReader.Create(input));
			}
		}
		return result;
	}

	public static byte[] ObjectToBytes(object valueToConvert)
	{
		byte[] result = null;
		if (valueToConvert != null)
		{
			using MemoryStream memoryStream = new MemoryStream();
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.Serialize(memoryStream, valueToConvert);
			result = memoryStream.ToArray();
		}
		return result;
	}

	public static object BytesToObject(byte[] valueToConvert)
	{
		object result = null;
		if (valueToConvert != null)
		{
			using MemoryStream serializationStream = new MemoryStream(valueToConvert);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			binaryFormatter.AssemblyFormat = FormatterAssemblyStyle.Simple;
			result = binaryFormatter.Deserialize(serializationStream);
		}
		return result;
	}

	public static IEnumerable<Workload> GetWorkloadsFromEnum(Workload workloads)
	{
		HashSet<Workload> hashSet = new HashSet<Workload>();
		foreach (Workload value in Enum.GetValues(typeof(Workload)))
		{
			if (value != Workload.None && (workloads & value) == value)
			{
				hashSet.Add(value);
			}
		}
		return hashSet;
	}

	public static IEnumerable<IEnumerable<T>> Split<T>(IEnumerable<T> collection, int size)
	{
		if (collection == null || !collection.Any())
		{
			yield break;
		}
		int count = collection.Count();
		for (int i = 0; i <= count / size; i++)
		{
			int index = i * size;
			if (index < count)
			{
				yield return collection.Skip(index).Take(size);
			}
		}
	}

	public static string GetAssemblyFileVersion()
	{
		return FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion;
	}

	public static bool IsSystemFatal(Exception ex)
	{
		if (!(ex is AccessViolationException) && !(ex is AppDomainUnloadedException) && !(ex is BadImageFormatException) && !(ex is DataMisalignedException) && !(ex is InsufficientExecutionStackException) && !(ex is InvalidOperationException) && !(ex is MemberAccessException) && !(ex is OutOfMemoryException) && !(ex is StackOverflowException) && !(ex is TypeInitializationException) && !(ex is TypeLoadException) && !(ex is TypeUnloadedException) && !(ex is UnauthorizedAccessException) && !(ex is ThreadAbortException) && !(ex is InternalBufferOverflowException))
		{
			return ex is SecurityException;
		}
		return true;
	}
}
