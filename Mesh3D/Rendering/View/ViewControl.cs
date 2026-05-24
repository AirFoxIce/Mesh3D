using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Mesh3D.Rendering.View
{
    // Управляет видом через мышь
    public class ViewControl
    {
        private ViewState view;

        private Point lastMousePos;

        private bool isDragging;
        private bool isRotating;

        public ViewControl(ViewState view)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
        }

        // Заменить состояние вида, если оно пересоздано
        public void SetView(ViewState view)
        {
            this.view = view ?? throw new ArgumentNullException(nameof(view));
        }

        // Нажатие мыши
        public void MouseDown(MouseEventArgs e)
        {
            lastMousePos = e.Location;

            if (e.Button == MouseButtons.Left)
                isDragging = true;

            if (e.Button == MouseButtons.Right)
                isRotating = true;
        }

        // Движение мыши
        public bool MouseMove(MouseEventArgs e)
        {
            int dx = e.X - lastMousePos.X;
            int dy = e.Y - lastMousePos.Y;

            bool changed = false;

            if (isDragging)
            {
                view.Move(dx, dy);
                changed = true;
            }

            if (isRotating)
            {
                view.Rotate(-dx, -dy);
                changed = true;
            }

            lastMousePos = e.Location;

            return changed;
        }

        // Отпускание мыши
        public void MouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                isDragging = false;

            if (e.Button == MouseButtons.Right)
                isRotating = false;
        }

        // Колесико мыши
        public bool MouseWheel(MouseEventArgs e)
        {
            float newScale = e.Delta > 0
                ? view.Scale * 1.1f
                : view.Scale * 0.9f;

            view.SetScaleAt(newScale, e.X, e.Y);

            return true;
        }

        // Вход мыши в область отрисовки
        public void MouseEnter(Control control)
        {
            control.Focus();
        }

        // Изменение размера области отрисовки
        public bool Resize(int width, int height)
        {
            view.SetCenter(width / 2, height / 2);
            return true;
        }
    }
}
