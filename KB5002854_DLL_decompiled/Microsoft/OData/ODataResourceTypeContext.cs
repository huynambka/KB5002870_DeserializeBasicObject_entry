using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData;

internal class ODataResourceTypeContext : IODataResourceTypeContext
{
	internal sealed class ODataResourceTypeContextWithoutModel : ODataResourceTypeContext
	{
		private readonly ODataResourceSerializationInfo serializationInfo;

		public override string NavigationSourceName => serializationInfo.NavigationSourceName;

		public override string NavigationSourceEntityTypeName => serializationInfo.NavigationSourceEntityTypeName;

		public override string NavigationSourceFullTypeName
		{
			get
			{
				if (IsFromCollection)
				{
					return EdmLibraryExtensions.GetCollectionTypeName(serializationInfo.NavigationSourceEntityTypeName);
				}
				return serializationInfo.NavigationSourceEntityTypeName;
			}
		}

		public override EdmNavigationSourceKind NavigationSourceKind => serializationInfo.NavigationSourceKind;

		public override string ExpectedResourceTypeName => serializationInfo.ExpectedTypeName;

		public override IEdmStructuredType ExpectedResourceType => null;

		public override bool IsMediaLinkEntry => false;

		public override bool IsFromCollection => serializationInfo.IsFromCollection;

		internal ODataResourceTypeContextWithoutModel(ODataResourceSerializationInfo serializationInfo)
			: base(throwIfMissingTypeInfo: false)
		{
			this.serializationInfo = serializationInfo;
		}
	}

	internal sealed class ODataResourceTypeContextWithModel : ODataResourceTypeContext
	{
		private readonly IEdmNavigationSource navigationSource;

		private readonly IEdmEntityType navigationSourceEntityType;

		private readonly string navigationSourceName;

		private readonly bool isMediaLinkEntry;

		private readonly bool isFromCollection;

		private string navigationSourceFullTypeName;

		private string navigationSourceEntityTypeName;

		public override string NavigationSourceName => navigationSourceName;

		public override string NavigationSourceEntityTypeName
		{
			get
			{
				if (navigationSourceEntityType != null)
				{
					navigationSourceEntityTypeName = ExtensionMethods.FullName((IEdmSchemaElement)(object)navigationSourceEntityType);
				}
				return navigationSourceEntityTypeName;
			}
		}

		public override string NavigationSourceFullTypeName
		{
			get
			{
				if (navigationSource != null)
				{
					navigationSourceFullTypeName = ExtensionMethods.FullTypeName(navigationSource.Type);
				}
				return navigationSourceFullTypeName;
			}
		}

		public override EdmNavigationSourceKind NavigationSourceKind => ExtensionMethods.NavigationSourceKind(navigationSource);

		public override string ExpectedResourceTypeName => ExtensionMethods.FullTypeName((IEdmType)(object)expectedResourceType);

		public override IEdmStructuredType ExpectedResourceType => expectedResourceType;

		public override bool IsMediaLinkEntry => isMediaLinkEntry;

		public override bool IsFromCollection => isFromCollection;

		internal IEdmEntityType NavigationSourceEntityType => navigationSourceEntityType;

		internal ODataResourceTypeContextWithModel(IEdmNavigationSource navigationSource, IEdmEntityType navigationSourceEntityType, IEdmStructuredType expectedResourceType)
			: base(expectedResourceType, throwIfMissingTypeInfo: false)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Invalid comparison between Unknown and I4
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Invalid comparison between Unknown and I4
			this.navigationSource = navigationSource;
			this.navigationSourceEntityType = navigationSourceEntityType;
			IEdmContainedEntitySet val = (IEdmContainedEntitySet)(object)((navigationSource is IEdmContainedEntitySet) ? navigationSource : null);
			if (val != null && (int)ExtensionMethods.TypeKind(((IEdmProperty)val.NavigationProperty).Type) == 4)
			{
				isFromCollection = true;
			}
			IEdmUnknownEntitySet val2 = (IEdmUnknownEntitySet)(object)((navigationSource is IEdmUnknownEntitySet) ? navigationSource : null);
			if (val2 != null && (int)((IEdmNavigationSource)val2).Type.TypeKind == 4)
			{
				isFromCollection = true;
			}
			navigationSourceName = ((this.navigationSource == null) ? null : ((IEdmNamedElement)this.navigationSource).Name);
			IEdmStructuredType obj = base.expectedResourceType;
			IEdmEntityType val3 = (IEdmEntityType)(object)((obj is IEdmEntityType) ? obj : null);
			isMediaLinkEntry = val3 != null && val3.HasStream;
		}
	}

	protected IEdmStructuredType expectedResourceType;

	protected string expectedResourceTypeName;

	private readonly bool throwIfMissingTypeInfo;

	public virtual string NavigationSourceName => ValidateAndReturn<string>(null);

	public virtual string NavigationSourceEntityTypeName => ValidateAndReturn<string>(null);

	public virtual string NavigationSourceFullTypeName => ValidateAndReturn<string>(null);

	public virtual EdmNavigationSourceKind NavigationSourceKind => (EdmNavigationSourceKind)0;

	public virtual string ExpectedResourceTypeName
	{
		get
		{
			if (expectedResourceTypeName == null)
			{
				expectedResourceTypeName = ((expectedResourceType == null) ? null : ExtensionMethods.FullTypeName((IEdmType)(object)expectedResourceType));
			}
			return expectedResourceTypeName;
		}
	}

	public virtual IEdmStructuredType ExpectedResourceType => expectedResourceType;

	public virtual bool IsFromCollection => false;

	public virtual bool IsMediaLinkEntry => false;

	private ODataResourceTypeContext(bool throwIfMissingTypeInfo)
	{
		this.throwIfMissingTypeInfo = throwIfMissingTypeInfo;
	}

	private ODataResourceTypeContext(IEdmStructuredType expectedResourceType, bool throwIfMissingTypeInfo)
	{
		this.expectedResourceType = expectedResourceType;
		this.throwIfMissingTypeInfo = throwIfMissingTypeInfo;
	}

	internal static ODataResourceTypeContext Create(ODataResourceSerializationInfo serializationInfo, IEdmNavigationSource navigationSource, IEdmEntityType navigationSourceEntityType, IEdmStructuredType expectedResourceType, bool throwIfMissingTypeInfo)
	{
		if (serializationInfo != null)
		{
			return new ODataResourceTypeContextWithoutModel(serializationInfo);
		}
		if (expectedResourceType != null && ((IEdmType)(object)expectedResourceType).IsODataComplexTypeKind())
		{
			return new ODataResourceTypeContextWithModel(null, null, expectedResourceType);
		}
		if (navigationSource != null && expectedResourceType != null)
		{
			return new ODataResourceTypeContextWithModel(navigationSource, navigationSourceEntityType, expectedResourceType);
		}
		return new ODataResourceTypeContext(expectedResourceType, throwIfMissingTypeInfo);
	}

	private T ValidateAndReturn<T>(T value) where T : class
	{
		if (throwIfMissingTypeInfo && value == null)
		{
			throw new ODataException(Strings.ODataResourceTypeContext_MetadataOrSerializationInfoMissing);
		}
		return value;
	}
}
