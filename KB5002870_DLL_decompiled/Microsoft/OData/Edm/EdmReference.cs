using System;
using System.Collections.Generic;

namespace Microsoft.OData.Edm;

public class EdmReference : IEdmReference, IEdmElement
{
	private Uri uri;

	private List<IEdmInclude> includes = new List<IEdmInclude>();

	private List<IEdmIncludeAnnotations> includeAnnotations = new List<IEdmIncludeAnnotations>();

	public Uri Uri => uri;

	public IEnumerable<IEdmInclude> Includes => includes;

	public IEnumerable<IEdmIncludeAnnotations> IncludeAnnotations => includeAnnotations;

	public EdmReference(Uri uri)
	{
		this.uri = uri;
	}

	public void AddInclude(IEdmInclude edmInclude)
	{
		includes.Add(edmInclude);
	}

	public void AddIncludeAnnotations(IEdmIncludeAnnotations edmIncludeAnnotations)
	{
		includeAnnotations.Add(edmIncludeAnnotations);
	}
}
