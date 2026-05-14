using TaskList.ValueObjects;
using Task = TaskList.Domain.Task;

namespace TaskList.Tests.Domain;

public class TaskTests
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void When_Creating_Task_Then_It_Should_Be_Created()
    {
        //Arrange
        var task = new Task();
        var deadLine = new Deadline(DateTime.Now.AddDays(1));

        //Act
        task.Create("1", "Test Task", 121, deadLine);

        //Assert
        Assert.That(task.Id, Is.EqualTo("1"));
        Assert.That(task.Title, Is.EqualTo("Test Task"));
        Assert.That(task.ProjectId, Is.EqualTo(121));
        Assert.That(task.Deadline, Is.EqualTo(deadLine));
    }

    [Test]
    public void When_Creating_Task_Without_Deadline_Then_It_Should_Be_Created()
    {
        //Arrange
        var task = new Task();

        //Act
        task.Create("1", "Test Task", 121, null);

        //Assert
        Assert.That(task.Id, Is.EqualTo("1"));
        Assert.That(task.Title, Is.EqualTo("Test Task"));
        Assert.That(task.ProjectId, Is.EqualTo(121));
    }
}