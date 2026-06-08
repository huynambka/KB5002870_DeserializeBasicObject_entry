using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

public sealed class KeySegment : ODataPathSegment
{
	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "Using key value pair is exactly what we want here.")]
	private readonly ReadOnlyCollection<KeyValuePair<string, object>> keys;

	private readonly IEdmEntityType edmType;

	private readonly IEdmNavigationSource navigationSource;

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "Using key value pair is exactly what we want here.")]
	public IEnumerable<KeyValuePair<string, object>> Keys
	{
		[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "Using key value pair is exactly what we want here.")]
		get
		{
			return keys.AsEnumerable();
		}
	}

	public override IEdmType EdmType => (IEdmType)(object)edmType;

	public IEdmNavigationSource NavigationSource => navigationSource;

	[SuppressMessage("DataWeb.Usage", "AC0003:MethodCallNotAllowed", Justification = "Rule only applies to ODataLib Serialization code.")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "Using key value pair is exactly what we want here.")]
	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "Using key value pair is exactly what we want here.")]
	public KeySegment(IEnumerable<KeyValuePair<string, object>> keys, IEdmEntityType edmType, IEdmNavigationSource navigationSource)
	{
		this.keys = new ReadOnlyCollection<KeyValuePair<string, object>>(keys.ToList());
		this.edmType = edmType;
		this.navigationSource = navigationSource;
		base.SingleResult = true;
		if (navigationSource != null)
		{
			ExceptionUtil.ThrowIfTypesUnrelated((IEdmType)(object)edmType, (IEdmType)(object)ExtensionMethods.EntityType(navigationSource), "KeySegments");
		}
	}

	public KeySegment(ODataPathSegment previous, IEnumerable<KeyValuePair<string, object>> keys, IEdmEntityType edmType, IEdmNavigationSource navigationSource)
		: this(keys, edmType, navigationSource)
	{
		if (previous != null)
		{
			CopyValuesFrom(previous);
			base.SingleResult = true;
		}
	}

	public override T TranslateWith<T>(PathSegmentTranslator<T> translator)
	{
		ExceptionUtils.CheckArgumentNotNull(translator, "translator");
		return translator.Translate(this);
	}

	public override void HandleWith(PathSegmentHandler handler)
	{
		ExceptionUtils.CheckArgumentNotNull(handler, "handler");
		handler.Handle(this);
	}

	internal override bool Equals(ODataPathSegment other)
	{
		ExceptionUtils.CheckArgumentNotNull(other, "other");
		if (other is KeySegment keySegment && keySegment.Keys.SequenceEqual(Keys) && (object)keySegment.EdmType == edmType)
		{
			return keySegment.NavigationSource == navigationSource;
		}
		return false;
	}
}
