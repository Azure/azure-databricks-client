// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace Microsoft.Azure.Databricks.Client.Models;

public abstract record JobRunBaseSettings<TTaskSetting> : IJsonOnDeserialized
    where TTaskSetting : TaskSettings, new()
{
    /// <summary>
    /// A list of task specifications to be executed by this job.
    /// </summary>
    [JsonPropertyName("tasks")]
    public List<TTaskSetting> Tasks { get; set; } = new();

    /// <summary>
    /// An optional set of email addresses that will be notified when runs of this job begin or complete as well as when this job is deleted. The default behavior is to not send any emails.
    /// </summary>
    [JsonPropertyName("email_notifications")]
    public JobEmailNotifications EmailNotifications { get; set; }

    /// <summary>
    /// An optional set of webhook addresses that will be notified when runs of this job begin or complete as well as when this job is deleted. The default behavior is to not send any webhook notifications.
    /// </summary>
    [JsonPropertyName("webhook_notifications")]
    public JobWebhookNotifications WebhookNotifications { get; set; }

    [JsonPropertyName("notification_settings")]
    public NotificationSettings NotificationSettings { get; set; }

    /// <summary>
    /// A list of job level parameters.
    /// </summary>
    [JsonPropertyName("parameters")]
    public List<JobParameter> Parameters { get; set; } = new();

    [JsonPropertyName("queue")]
    public QueueSettings QueueSettings { get; set; }

    /// <summary>
    /// A list of task execution environment specifications that can be referenced by serverless tasks of this job.
    /// An environment is required to be present for serverless tasks. For serverless notebook tasks, the environment
    /// is accessible in the notebook environment panel. For other serverless tasks, the task environment is required
    /// to be specified using <see cref="BaseTask.EnvironmentKey"/> in the task settings.
    /// </summary>
    [JsonPropertyName("environments")]
    public List<JobEnvironment> Environments { get; set; }

    public void OnDeserialized()
    {
        var taskMap = this.Tasks.ToDictionary(
            task => task.TaskKey,
            task => task
        );

        foreach (var task in this.Tasks.Where(task => task.DependsOn != null))
        {
            task.DependsOn =
                from dep in task.DependsOn ?? Enumerable.Empty<HasTaskKey>()
                select taskMap[dep.TaskKey];
        }
    }

    /// <summary>
    /// An optional timeout applied to each run of this job. The default behavior is to have no timeout.
    /// </summary>
    [JsonPropertyName("timeout_seconds")]
    public int TimeoutSeconds { get; set; }

    /// <summary>
    /// An optional specification for a remote repository containing the notebooks used by this job's notebook tasks.
    /// </summary>
    [JsonPropertyName("git_source")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public GitSource GitSource { get; set; }

    public TTaskSetting AddTask(string taskKey, SparkJarTask task,
        IEnumerable<HasTaskKey> dependsOn = default, int? timeoutSeconds = default)
    {
        var taskSetting = new TTaskSetting
        {
            TaskKey = taskKey,
            SparkJarTask = task,
            DependsOn = dependsOn,
            TimeoutSeconds = timeoutSeconds
        };

        this.Tasks.Add(taskSetting);
        return taskSetting;
    }

    public TTaskSetting AddTask(string taskKey, SparkPythonTask task,
        IEnumerable<HasTaskKey> dependsOn = default, int? timeoutSeconds = default)
    {
        var taskSetting = new TTaskSetting
        {
            TaskKey = taskKey,
            SparkPythonTask = task,
            DependsOn = dependsOn,
            TimeoutSeconds = timeoutSeconds
        };

        this.Tasks.Add(taskSetting);
        return taskSetting;
    }

    public TTaskSetting AddTask(string taskKey, NotebookTask task,
        IEnumerable<HasTaskKey> dependsOn = default, int? timeoutSeconds = default)
    {
        var taskSetting = new TTaskSetting
        {
            TaskKey = taskKey,
            NotebookTask = task,
            DependsOn = dependsOn,
            TimeoutSeconds = timeoutSeconds
        };
        this.Tasks.Add(taskSetting);
        return taskSetting;
    }
    public TTaskSetting AddTask(string taskKey, SparkSubmitTask task,
        IEnumerable<HasTaskKey> dependsOn = default, int? timeoutSeconds = default)
    {
        var taskSetting = new TTaskSetting
        {
            TaskKey = taskKey,
            SparkSubmitTask = task,
            DependsOn = dependsOn,
            TimeoutSeconds = timeoutSeconds
        };

        this.Tasks.Add(taskSetting);
        return taskSetting;
    }

    public TTaskSetting AddTask(string taskKey, PipelineTask task,
        IEnumerable<HasTaskKey> dependsOn = default, int? timeoutSeconds = default)
    {
        var taskSetting = new TTaskSetting
        {
            TaskKey = taskKey,
            PipelineTask = task,
            DependsOn = dependsOn,
            TimeoutSeconds = timeoutSeconds
        };
        this.Tasks.Add(taskSetting);
        return taskSetting;
    }

    public TTaskSetting AddTask(string taskKey, PythonWheelTask task,
        IEnumerable<HasTaskKey> dependsOn = default, int? timeoutSeconds = default)
    {
        var taskSetting = new TTaskSetting
        {
            TaskKey = taskKey,
            PythonWheelTask = task,
            DependsOn = dependsOn,
            TimeoutSeconds = timeoutSeconds
        };

        this.Tasks.Add(taskSetting);
        return taskSetting;
    }
}

public record JobCluster
{
    /// <summary>
    /// A unique name for the job cluster. This field is required and must be unique within the job.
    /// `JobTaskSettings` may refer to this field to determine which cluster to launch for the task execution.
    /// </summary>
    [JsonPropertyName("job_cluster_key")]
    public string JobClusterKey { get; set; }

    [JsonPropertyName("new_cluster")]
    public ClusterAttributes NewCluster { get; set; }
}

public enum JobFormat
{
    SINGLE_TASK,
    MULTI_TASK
}

/// <summary>
/// Settings for a job. These settings can be updated using the resetJob method.
/// </summary>
public record JobSettings : JobRunBaseSettings<JobTaskSettings>
{
    /// <summary>
    /// Adds a cron schedule to a job
    /// </summary>
    /// <param name="cronSchedule"></param>
    /// <returns></returns>
    public JobSettings WithSchedule(CronSchedule cronSchedule)
    {
        Schedule = cronSchedule;
        return this;
    }

    /// <summary>
    /// Adds a continuous trigger to a job.
    /// When you run your job with the continuous trigger, Databricks Jobs ensures there is always one active run of the job.
    /// </summary>
    /// <param name="continuousTrigger">The continuous trigger settings.</param>
    /// <returns>The updated JobSettings instance.</returns>
    public JobSettings WithContinuous(ContinuousTrigger continuousTrigger)
    {
        Continuous = continuousTrigger;
        return this;
    }

    /// <summary>
    /// Adds a trigger configuration to a job (for file arrival or table update triggers).
    /// </summary>
    /// <param name="triggerSettings">The trigger settings.</param>
    /// <returns>The updated JobSettings instance.</returns>
    public JobSettings WithTrigger(TriggerSettings triggerSettings)
    {
        Trigger = triggerSettings;
        return this;
    }

    /// <summary>
    /// An optional name for the job. The default value is Untitled.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; }

    /// <summary>
    /// An optional description for the job.
    /// </summary>
    [JsonPropertyName("description")]
    public string Description { get; set; }

    /// <summary>
    /// A map of tags associated with the job. These are forwarded to the cluster as cluster tags for jobs clusters, and are subject to the same limitations as cluster tags. A maximum of 25 tags can be added to the job.
    /// </summary>
    [JsonPropertyName("tags")]
    public Dictionary<string, string> Tags { get; set; }

    /// <summary>
    /// A list of job cluster specifications that can be shared and reused by tasks of this job. Libraries cannot be declared in a shared job cluster. You must declare dependent libraries in task settings.
    /// </summary>
    [JsonPropertyName("job_clusters")]
    public IEnumerable<JobCluster> JobClusters { get; set; }

    /// <summary>
    /// An optional periodic schedule for this job. The default behavior is that the job only runs when triggered by clicking "Run Now" in the Jobs UI or sending an API request to `runNow`.
    /// </summary>
    [JsonPropertyName("schedule")]
    public CronSchedule Schedule { get; set; }

    /// <summary>
    /// An optional continuous trigger that ensures there is always one active run of the job.
    /// </summary>
    [JsonPropertyName("continuous")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ContinuousTrigger Continuous { get; set; }

    /// <summary>
    /// An optional trigger configuration. Use this to set file arrival or table update triggers.
    /// </summary>
    [JsonPropertyName("trigger")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TriggerSettings Trigger { get; set; }

    /// <summary>
    /// An optional maximum allowed number of concurrent runs of the job.
    /// Set this value if you want to be able to execute multiple runs of the same job concurrently. This is useful for example if you trigger your job on a frequent schedule and want to allow consecutive runs to overlap with each other, or if you want to trigger multiple runs which differ by their input parameters.
    /// This setting affects only new runs. For example, suppose the job’s concurrency is 4 and there are 4 concurrent active runs. Then setting the concurrency to 3 won’t kill any of the active runs. However, from then on, new runs will be skipped unless there are fewer than 3 active runs.
    /// This value cannot exceed 1000. Setting this value to 0 will cause all new runs to be skipped. The default behavior is to allow only 1 concurrent run.
    /// </summary>
    [JsonPropertyName("max_concurrent_runs")]
    public int? MaxConcurrentRuns { get; set; }

    /// <summary>
    /// Used to tell what is the format of the job. This field is ignored in Create/Update/Reset calls. When using the Jobs API 2.1 this value is always set to `"MULTI_TASK"`.
    /// </summary>
    [JsonPropertyName("format")]
    public JobFormat Format { get; set; }

    /// <summary>
    /// Write-only setting, available only in Create/Update/Reset and Submit calls. Specifies the user or service principal that the job runs as. If not specified, the job runs as the user who created the job.
    /// </summary>
    [JsonPropertyName("run_as")]
    public RunAs RunAs { get; set; }
}

public record QueueSettings
{
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }
}

public record NotificationSettings
{
    /// <summary>
    /// If true, do not send notifications to recipients specified in on_failure if the run is skipped.
    /// </summary>
    [JsonPropertyName("no_alert_for_skipped_runs")]
    public bool NoAlertForSkippedRuns { get; set; }

    /// <summary>
    /// If true, do not send notifications to recipients specified in on_failure if the run is canceled.
    /// </summary>
    [JsonPropertyName("no_alert_for_canceled_runs")]
    public bool NoAlertForCanceledRuns { get; set; }

    /// <summary>
    /// If true, do not send notifications to recipients specified in on_start for the retried runs and
    /// do not send notifications to recipients specified in on_failure until the last retry of the run.
    /// </summary>
    [JsonPropertyName("alert_on_last_attempt")]
    public bool AlertOnLastAttempt { get; set; }
}

/// <summary>
/// Settings for a one-time run.
/// </summary>
public record RunSubmitSettings : JobRunBaseSettings<RunSubmitTaskSettings>
{
    /// <summary>
    /// An optional name for the run. The default value is Untitled.
    /// </summary>
    [JsonPropertyName("run_name")]
    public string RunName { get; set; }
}

/// <summary>
/// Job level parameter.
/// </summary>
public record JobParameter
{
    /// <summary>
    /// A parameter name.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; }

    /// <summary>
    /// A parameter default value.
    /// </summary>
    [JsonPropertyName("default")]
    public string Default { get; set; }
}

public record JobRunParameter : JobParameter
{
    /// <summary>
    /// Parameter value. Null if no value was provided.
    /// </summary>
    [JsonPropertyName("value")]
    public string Value { get; set; }
}
