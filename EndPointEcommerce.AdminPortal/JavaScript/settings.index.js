// Copyright 2025 End Point Corporation. Apache License, version 2.0.

window.addEventListener('DOMContentLoaded', _event => {
    const apiKeyInput = document.getElementById('GoogleUcpApiKey');
    const toggleApiKeyVisibility = document.getElementById('toggleApiKeyVisibility');

    if (!apiKeyInput || !toggleApiKeyVisibility)
        return;

    toggleApiKeyVisibility.addEventListener('click', () => {
        const reveal = apiKeyInput.type === 'password';
        apiKeyInput.type = reveal ? 'text' : 'password';
        toggleApiKeyVisibility.textContent = reveal ? 'Hide' : 'Show';
        toggleApiKeyVisibility.setAttribute('aria-pressed', String(reveal));
    });
});
