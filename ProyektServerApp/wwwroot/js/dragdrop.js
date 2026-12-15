window.kanbanDrag = {
    init: function (dotNetRef, boardSelector) {
        const board = document.querySelector(boardSelector);
        if (!board) return;

        let draggedId = null;

        board.addEventListener('dragstart', (e) => {
            const card = e.target.closest('.kanban-card');
            if (!card) return;
            draggedId = card.dataset.id;
            e.dataTransfer.setData('text/plain', draggedId);
            e.dataTransfer.effectAllowed = 'move';
        });

        board.addEventListener('dragover', (e) => {
            if (e.target.closest('.kanban-col')) {
                e.preventDefault();
                e.dataTransfer.dropEffect = 'move';
            }
        });

        board.addEventListener('drop', (e) => {
            const col = e.target.closest('.kanban-col');
            if (!col) return;
            e.preventDefault();
            const id = e.dataTransfer.getData('text/plain') || draggedId;
            const status = col.dataset.status;
            if (id && status) {
                dotNetRef.invokeMethodAsync('OnDropCard', parseInt(id), parseInt(status));
            }
            draggedId = null;
        });
    }
};