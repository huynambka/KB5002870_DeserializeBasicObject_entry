using System;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

public static class AjaxRenderExceptionCreator
{
	public static BpmRenderingException GenericWebPartChildControlIsNull()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		return new BpmRenderingException(InternalHelper.GetString("Ajax_GenericWebPartChildControlIsNull"), (ErrorCode)21211);
	}

	public static BpmRenderingException InvalidClientTransformerRecord()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		return new BpmRenderingException(InternalHelper.GetString("Ajax_InvalidClientTransformerRecord"), (ErrorCode)212001);
	}

	public static BpmRenderingException InvalidClientProviderRecord()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		return new BpmRenderingException(InternalHelper.GetString("Ajax_InvalidClientProviderRecord"), (ErrorCode)21202);
	}

	public static BpmRenderingException InvalidClientConnectionRecord()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		return new BpmRenderingException(InternalHelper.GetString("Ajax_InvalidClientConnectionRecord"), (ErrorCode)21204);
	}

	public static BpmRenderingException InvalidConsumerWebPartAssemblyName(string assemblyQualifiedName)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("Ajax_InvalidConsumerWebPartAssemblyName"), new object[1] { assemblyQualifiedName });
		return new BpmRenderingException(text, (ErrorCode)21205);
	}

	public static BpmRenderingException ConsumerWebPartNotClientConnectable(string assemblyQualifiedName)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("Ajax_ConsumerWebPartNotClientConnectable"), new object[1] { assemblyQualifiedName });
		return new BpmRenderingException(text, (ErrorCode)21206);
	}

	public static BpmRenderingException InvalidProviderWebPartAssemblyName(string assemblyQualifiedName)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("Ajax_InvalidProviderWebPartAssemblyName"), new object[1] { assemblyQualifiedName });
		return new BpmRenderingException(text, (ErrorCode)21207);
	}

	public static BpmRenderingException ProviderWebPartNotClientConnectable(string assemblyQualifiedName)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("Ajax_ProviderWebPartNotClientConnectable"), new object[1] { assemblyQualifiedName });
		return new BpmRenderingException(text, (ErrorCode)21208);
	}

	public static BpmRenderingException InvalidTransformerControlAssemblyName(string assemblyQualifiedName)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("Ajax_InvalidTransformerControlAssemblyName"), new object[1] { assemblyQualifiedName });
		return new BpmRenderingException(text, (ErrorCode)21209);
	}

	public static BpmRenderingException TransformerControlNotClientConnectable(string assemblyQualifiedName)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string text = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("Ajax_TransformerControlNotClientConnectable"), new object[1] { assemblyQualifiedName });
		return new BpmRenderingException(text, (ErrorCode)21210);
	}

	public static BpmRenderingException InvalidAjaxRenderRequestRecord()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		string text = InternalHelper.GetString("Ajax_InvalidAjaxRenderRequestRecord");
		return new BpmRenderingException(text, (ErrorCode)21213);
	}

	public static BpmRenderingException InvalidClientConsumerRecord()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		return new BpmRenderingException(InternalHelper.GetString("Ajax_InvalidClientConsumerRecord"), (ErrorCode)21212);
	}

	public static InvalidOperationException InvalidProviderConnectionPointSignature(string methodName, string controlFullName)
	{
		string message = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("Ajax_InvalidProviderConnectionPointSignature"), new object[2] { methodName, controlFullName });
		return new InvalidOperationException(message);
	}

	public static InvalidOperationException InvalidConsumerConnectionPointSignature(string methodName, string controlFullName)
	{
		string message = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("Ajax_InvalidConsumerConnectionPointSignature"), new object[2] { methodName, controlFullName });
		return new InvalidOperationException(message);
	}

	public static InvalidOperationException MissingConsumerConnectionPoint(string controlFullName)
	{
		string message = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("Ajax_MissingConsumerConnectionPoint"), new object[1] { controlFullName });
		return new InvalidOperationException(message);
	}

	public static InvalidOperationException MissingProviderConnectionPoint(string controlFullName)
	{
		string message = string.Format(InternalHelper.GetCultureInfo(), InternalHelper.GetString("Ajax_MissingProviderConnectionPoint"), new object[1] { controlFullName });
		return new InvalidOperationException(message);
	}
}
