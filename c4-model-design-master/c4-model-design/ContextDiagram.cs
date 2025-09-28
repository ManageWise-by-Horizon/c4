using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class ContextDiagram
    {
        private readonly C4 c4;

        public ContextDiagram(C4 c4)
        {
            this.c4 = c4;
        }

        public void Generate()
        {
            AddRelationships();
            CreateView();
        }

        private void AddRelationships()
        {

        }

        private void CreateView()
        {
            // Buscar el sistema principal ya creado
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            
            var contextView = c4.ViewSet.CreateSystemContextView(
                scrumPlatform,
                "SystemContext",
                "Diagrama de contexto del sistema de gestión de proyectos Scrum"
            );

            contextView.AddAllSoftwareSystems();
            contextView.AddAllPeople();
        }
    }
}
