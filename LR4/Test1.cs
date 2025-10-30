using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;

namespace ArrayAnalysis.Tests
{
    [TestClass]
    public class ArrayProcessorTests
    {
        [TestMethod]
        public void FindMinPositiveElements_WithPositiveNumbers_ReturnsCorrectMin()
        {
            // Arrange
            var processor = new ArrayProcessor(5);
            // Принудительно устанавливаем тестовый массив
            var testArray = new double[] { 5.5, 2.3, -1.0, 2.3, 8.9 };
            processor.GetType().GetProperty("Array").SetValue(processor, testArray);

            // Act
            var result = processor.FindMinPositiveElements();

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.IsTrue(result.All(x => x == 2.3));
        }

        [TestMethod]
        public void FindMinPositiveElements_NoPositiveNumbers_ReturnsEmptyList()
        {
            // Arrange
            var processor = new ArrayProcessor(5);
            var testArray = new double[] { -5.5, -2.3, -1.0, -8.9 };
            processor.GetType().GetProperty("Array").SetValue(processor, testArray);

            // Act
            var result = processor.FindMinPositiveElements();

            // Assert
            Assert.AreEqual(0, result.Count);
        }

        [TestMethod]
        public void FindMinPositiveElements_SinglePositive_ReturnsSingleElement()
        {
            // Arrange
            var processor = new ArrayProcessor(5);
            var testArray = new double[] { -5.5, 1.5, -1.0, -8.9 };
            processor.GetType().GetProperty("Array").SetValue(processor, testArray);

            // Act
            var result = processor.FindMinPositiveElements();

            // Assert
            Assert.AreEqual(1, result.Count);
            Assert.AreEqual(1.5, result[0]);
        }

        [TestMethod]
        public void GenerateArray_CreatesArrayWithCorrectSize()
        {
            // Arrange & Act
            int size = 10;
            var processor = new ArrayProcessor(size);

            // Assert
            Assert.AreEqual(size, processor.Array.Length);
        }

        // Негативные тесты
        [TestMethod]
        [ExpectedException(typeof(System.ArgumentException))]
        public void Constructor_NegativeSize_ThrowsException()
        {
            // Arrange & Act & Assert
            var processor = new ArrayProcessor(-5);
        }

        [TestMethod]
        public void FindMinPositiveElements_AllZero_ReturnsEmptyList()
        {
            // Arrange
            var processor = new ArrayProcessor(5);
            var testArray = new double[] { 0, 0, 0, 0, 0 };
            processor.GetType().GetProperty("Array").SetValue(processor, testArray);

            // Act
            var result = processor.FindMinPositiveElements();

            // Assert
            Assert.AreEqual(0, result.Count);
        }
    }
}
