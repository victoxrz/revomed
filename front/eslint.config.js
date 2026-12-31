// @ts-check
const eslint = require('@eslint/js');
const { defineConfig } = require('eslint/config');
const tseslint = require('typescript-eslint');
const angular = require('angular-eslint');

const envPattern = {
  group: ['**/environment.development', '**/environment.development.ts'],
  message: 'Import from environment.ts. The build swaps in the dev file.',
};
const apiPattern = {
  group: ['**/api', '**/api/**'],
  message: "Import generated code from '@api' only.",
};

module.exports = defineConfig([
  {
    files: ['**/*.ts'],
    extends: [
      eslint.configs.recommended,
      tseslint.configs.recommended,
      tseslint.configs.stylistic,
      angular.configs.tsRecommended,
    ],
    processor: angular.createProcessor(),
    rules: {
      '@angular-eslint/directive-selector': [
        'error',
        {
          type: 'attribute',
          prefix: 'revomed',
          style: 'camelCase',
        },
      ],
      '@angular-eslint/component-selector': [
        'error',
        [
          { type: 'element', prefix: 'revomed', style: 'kebab-case' },
          { type: 'attribute', prefix: 'revomed', style: 'camelCase' },
        ],
      ],
    },
  },
  {
    files: ['**/*.html'],
    extends: [angular.configs.templateRecommended, angular.configs.templateAccessibility],
    rules: {},
  },
  {
    files: ['src/**/*.ts'],
    rules: { 'no-restricted-imports': ['error', { patterns: [envPattern] }] },
  },
  {
    files: ['src/app/**/*.ts'], // later block wins, so it must list both
    rules: { 'no-restricted-imports': ['error', { patterns: [envPattern, apiPattern] }] },
  },
]);
