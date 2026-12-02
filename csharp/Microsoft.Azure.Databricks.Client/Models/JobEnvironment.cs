// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Microsoft.Azure.Databricks.Client.Models;

/// <summary>
/// An environment specification that can be referenced by serverless tasks of a job or a one-time run
/// via <see cref="BaseTask.EnvironmentKey"/>.
/// </summary>
public record JobEnvironment
{
    /// <summary>
    /// The key of an environment. It has to be unique within a job.
    /// </summary>
    [JsonPropertyName("environment_key")]
    public string EnvironmentKey { get; set; }

    /// <summary>
    /// The environment entity used to preserve serverless environment side panel, jobs' environment for non-notebook task, and DLT's environment for classic and serverless pipelines.
    /// </summary>
    [JsonPropertyName("spec")]
    public EnvironmentSpec Spec { get; set; }
}

/// <summary>
/// The specification of a serverless environment.
/// </summary>
public record EnvironmentSpec
{
    /// <summary>
    /// Use <see cref="EnvironmentVersion"/> instead.
    /// </summary>
    [Obsolete("This property is deprecated. Please use EnvironmentVersion instead.")]
    [JsonPropertyName("client")]
    public string Client { get; set; }

    /// <summary>
    /// The environment version of the serverless Python environment. Each version comes with a specific Python version and a set of Python packages.
    /// </summary>
    [JsonPropertyName("environment_version")]
    public string EnvironmentVersion { get; set; }

    /// <summary>
    /// List of pip dependencies, as supported by the version of pip in this environment. Each dependency is a valid pip requirements file line.
    /// </summary>
    [JsonPropertyName("dependencies")]
    public List<string> Dependencies { get; set; }
}
