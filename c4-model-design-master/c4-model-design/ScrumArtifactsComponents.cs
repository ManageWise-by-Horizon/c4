using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class ScrumArtifactsComponentsDiagram
    {
        private readonly C4 c4;

        // Scrum Artifacts Layers
        public Component ScrumArtifactsInterfaceLayer { get; private set; }
        public Component ScrumArtifactsApplicationLayer { get; private set; }
        public Component ScrumArtifactsDomainLayer { get; private set; }
        public Component ScrumArtifactsInfrastructureLayer { get; private set; }

        public ScrumArtifactsComponentsDiagram(C4 c4)
        {
            this.c4 = c4;
        }

        public void Generate()
        {
            AddElements();
            AddRelationships();
            ApplyStyles();
            CreateView();
        }

        private void AddElements()
        {
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var scrumArtifactsService = managewise.Containers.First(c => c.Name == "Scrum Artifacts Service");

            // Interface Layer
            ScrumArtifactsInterfaceLayer = scrumArtifactsService.AddComponent(
                "Scrum Artifacts Interface Layer",
                "Controladores REST que exponen endpoints para la gestión de artefactos Scrum.",
                "Spring Boot Controllers"
            );

            // Application Layer
            ScrumArtifactsApplicationLayer = scrumArtifactsService.AddComponent(
                "Scrum Artifacts Application Layer",
                "Servicios de aplicación que orquestan los casos de uso de negocio para artefactos y ceremonias Scrum.",
                "Spring Services"
            );

            // Domain Layer
            ScrumArtifactsDomainLayer = scrumArtifactsService.AddComponent(
                "Scrum Artifacts Domain Layer",
                "Modelo de dominio con entidades (Epics, User Stories, Sprints), agregados y lógica de negocio pura.",
                "Domain Model"
            );

            // Infrastructure Layer
            ScrumArtifactsInfrastructureLayer = scrumArtifactsService.AddComponent(
                "Scrum Artifacts Infrastructure Layer",
                "Repositorios y adaptadores para persistencia y comunicación con servicios externos como Google Meet.",
                "Spring Data JPA"
            );
        }

        private void AddRelationships()
        {
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var centralDatabase = managewise.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = managewise.Containers.First(c => c.Name == "API Gateway");
            var aiService = managewise.Containers.First(c => c.Name == "AI Integration Service");
            var notificationService = managewise.Containers.First(c => c.Name == "Notification Service");
            var projectService = managewise.Containers.First(c => c.Name == "Project Management Service");
            var googleMeet = c4.Model.SoftwareSystems.First(s => s.Name == "Google Meet");

            // Relaciones entre capas arquitectónicas
            apiGateway.Uses(ScrumArtifactsInterfaceLayer, "Envía solicitudes HTTP para gestionar artefactos Scrum", "HTTP/REST");
            ScrumArtifactsInterfaceLayer.Uses(ScrumArtifactsApplicationLayer, "Delega casos de uso de artefactos Scrum");
            ScrumArtifactsApplicationLayer.Uses(ScrumArtifactsDomainLayer, "Utiliza lógica de negocio de artefactos Scrum");
            ScrumArtifactsApplicationLayer.Uses(ScrumArtifactsInfrastructureLayer, "Solicita persistencia y acceso a datos");
            ScrumArtifactsInfrastructureLayer.Uses(ScrumArtifactsDomainLayer, "Reconstruye agregados de artefactos Scrum");
            ScrumArtifactsInfrastructureLayer.Uses(centralDatabase, "Persiste artefactos Scrum", "JDBC");

            // Relaciones con otros contenedores y sistemas
            ScrumArtifactsApplicationLayer.Uses(aiService, "Usa IA para priorización y sugerencias", "HTTP/REST");
            ScrumArtifactsApplicationLayer.Uses(projectService, "Consulta información de proyectos", "HTTP/REST");
            ScrumArtifactsApplicationLayer.Uses(notificationService, "Envía notificaciones de eventos de planning", "JMS");
            ScrumArtifactsInfrastructureLayer.Uses(googleMeet, "Crea reuniones para ceremonias de planning", "Google Meet API");
        }

        private void ApplyStyles()
        {
            // Los estilos para las capas arquitectónicas ya están definidos en ProjectComponents.cs
            // No necesitamos duplicarlos aquí, simplemente usamos los tags existentes
        }

        private void CreateView()
        {
            var managewise = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var scrumArtifactsService = managewise.Containers.First(c => c.Name == "Scrum Artifacts Service");
            
            var componentView = c4.ViewSet.CreateComponentView(
                scrumArtifactsService,
                "ScrumArtifactsComponents",
                "Componentes del servicio de Scrum Artifacts (Enfoque DDD)"
            );

            componentView.AddAllComponents();

            // Obtener contenedores y sistemas externos para la vista
            var centralDatabase = managewise.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = managewise.Containers.First(c => c.Name == "API Gateway");
            var aiService = managewise.Containers.First(c => c.Name == "AI Integration Service");
            var notificationService = managewise.Containers.First(c => c.Name == "Notification Service");
            var projectService = managewise.Containers.First(c => c.Name == "Project Management Service");
            var googleMeet = c4.Model.SoftwareSystems.First(s => s.Name == "Google Meet");

            componentView.Add(centralDatabase);
            componentView.Add(apiGateway);
            componentView.Add(aiService);
            componentView.Add(notificationService);
            componentView.Add(projectService);
            componentView.Add(googleMeet);

            // Aplicar tags para estilos de capas
            ScrumArtifactsInterfaceLayer.AddTags("Interface Layer");
            ScrumArtifactsApplicationLayer.AddTags("Application Layer");
            ScrumArtifactsDomainLayer.AddTags("Domain Layer");
            ScrumArtifactsInfrastructureLayer.AddTags("Infrastructure Layer");
        }
    }
}