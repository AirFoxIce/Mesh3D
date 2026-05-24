using Mesh3D.Core.Guiding;
using Mesh3D.Core.Meshes;
using Mesh3D.Input.Vtk;
using System;
using System.IO;

namespace Mesh3D.Input
{
    // Готовит входные данные сцены из vtk-файлов
    public class SceneInputLoader : ISceneInputLoader
    {
        private readonly IMeshReader _reader;
        private readonly IGuideExtractor _extractor;

        public SceneInputLoader(
            IMeshReader reader,
            IGuideExtractor extractor)
        {
            if (reader == null)
                throw new ArgumentNullException(nameof(reader));

            if (extractor == null)
                throw new ArgumentNullException(nameof(extractor));

            _reader = reader;
            _extractor = extractor;
        }

        public SceneInput LoadFolder(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("Путь к папке не задан.");

            string startPath = Path.Combine(folderPath, "start.vtk");
            string finishPath = Path.Combine(folderPath, "finish.vtk");
            string bridgePath = Path.Combine(folderPath, "bridge.vtk");
            string resultPath = Path.Combine(folderPath, "result.vtk");

            CheckFile(startPath);
            CheckFile(finishPath);
            CheckFile(bridgePath);
            CheckFile(resultPath);

            return Load(
                startPath,
                finishPath,
                bridgePath,
                resultPath);
        }

        public SceneInput Load(
            string startPath,
            string finishPath,
            string bridgePath,
            string resultPath)
        {
            Mesh startMesh = _reader.Read(startPath);
            Mesh finishMesh = _reader.Read(finishPath);
            Mesh bridgeMesh = _reader.Read(bridgePath);
            Mesh resultMesh = _reader.Read(resultPath);

            Guides guides = _extractor.Extract(
                startMesh,
                finishMesh,
                bridgeMesh);

            return new SceneInput(
                startMesh,
                finishMesh,
                guides,
                resultMesh);
        }

        private void CheckFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException(
                    "Не найден файл: " + Path.GetFileName(path),
                    path);
        }
    }
}