
using OpenCvSharp;

namespace YMH219_FaceRecognition_New.Services;

public class FaceDetectionService
{
    public int DetectFaces(
        string imagePath,
        string cascadePath,
        string outputPath)
    {
        using var image = Cv2.ImRead(imagePath);

        if (image.Empty())
            throw new Exception("Görsel yüklenemedi.");

        using var gray = new Mat();

        Cv2.CvtColor(
            image,
            gray,
            ColorConversionCodes.BGR2GRAY);

        Cv2.EqualizeHist(gray, gray);

        using var classifier =
            new CascadeClassifier(cascadePath);

        if (classifier.Empty())
            throw new Exception("Yüz algılama modeli yüklenemedi.");

        var faces = classifier.DetectMultiScale(
            gray,
            1.1,
            5,
            HaarDetectionTypes.ScaleImage,
            new OpenCvSharp.Size(35, 35)
        );

        foreach (var face in faces)
        {
            Cv2.Rectangle(
                image,
                face,
                new Scalar(209, 184, 39),
                3);

            Cv2.PutText(
                image,
                "FACE",
                new OpenCvSharp.Point(face.X, Math.Max(20, face.Y - 10)),
                HersheyFonts.HersheySimplex,
                0.7,
                new Scalar(209, 184, 39),
                2);
        }

        Cv2.ImWrite(outputPath, image);

        return faces.Length;
    }
}
