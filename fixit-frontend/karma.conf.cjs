module.exports = function (config) {
  config.set({
    basePath: '',
    frameworks: ['jasmine'],
    plugins: [
      require('karma-jasmine'),
      require('karma-chrome-launcher'),
      require('karma-jasmine-html-reporter'),
      require('karma-coverage')
    ],
    client: {
      jasmine: {
        random: true
      },
      clearContext: false
    },
    coverageReporter: {
      dir: require('path').resolve(__dirname, 'coverage/fixit-frontend'),
      reporters: [
        { type: 'html', subdir: 'report-html' },
        { type: 'text-summary', subdir: '.', file: 'summary.txt' },
        { type: 'lcovonly', subdir: '.', file: 'lcov.info' }
      ]
    },
    reporters: ['progress', 'coverage'],
    browsers: ['Chrome'],
    restartOnFileChange: true
  });
};
